
import json
import time

from django.conf import settings
from django.db import transaction

from ai_assistant.models import AIInteraction, PromptTemplate
from ai_assistant.services.groq_service import GroqAIService

from conversations.models import Conversation, Message
from complaint_analysis.models import ComplaintAnalysis
from summaries.models import ComplaintSummary
from integrations.models import IntegrationOutbox


class ComplaintAnalysisService:

    @staticmethod
    def generate_analysis(conversation_id):

        conversation = Conversation.objects.get(id=conversation_id)

        if conversation.status != Conversation.Status.COMPLETED:
            raise ValueError("Conversation is not completed.")

        # Prevent duplicate analysis and summary generation.
        existing_summary = ComplaintSummary.objects.filter(
            conversation=conversation
        ).order_by("-version").first()

        if existing_summary:
            return {
                "success": True,
                "analysis_id": str(existing_summary.analysis_id),
                "summary_id": str(existing_summary.id),
                "message": "Complaint analysis and summary already exist."
            }

        conversation_messages = Message.objects.filter(
            conversation=conversation
        ).exclude(
            role=Message.Role.SYSTEM
        ).order_by("sequence_number")

        if not conversation_messages.exists():
            raise ValueError("Conversation has no messages to analyse.")

        prompt = PromptTemplate.objects.filter(
            task_type="complaint_analysis",
            is_active=True
        ).order_by("-version").first()

        if not prompt:
            raise ValueError(
                "No active complaint analysis prompt found."
            )

        messages = [
            {
                "role": "system",
                "content": prompt.system_prompt
            }
        ]

        for message in conversation_messages:
            if message.role in [
                Message.Role.USER,
                Message.Role.ASSISTANT
            ]:
                messages.append({
                    "role": message.role,
                    "content": message.content
                })

        ai_interaction = AIInteraction.objects.create(
            conversation=conversation,
            prompt_template=prompt,
            provider="groq",
            model_name=settings.GROQ_MODEL,
            task_type="complaint_analysis",
            input_payload={"messages": messages},
            status=AIInteraction.Status.PENDING
        )

        start_time = time.monotonic()

        try:
            groq_service = GroqAIService()

            response = groq_service.generate_response(
                messages,
                temperature=0.2,
                max_tokens=1500
            )

            if not response or not response.strip():
                raise ValueError(
                    "Groq returned an empty analysis response."
                )

            analysis_data = json.loads(response)

            required_fields = [
                "category",
                "subcategory",
                "intent",
                "issue_description",
                "priority",
                "sentiment",
                "extracted_entities",
                "confidence",
                "summary",
                "root_cause",
                "suggested_solution"
            ]

            for field in required_fields:
                if field not in analysis_data:
                    raise ValueError(
                        f"Missing required AI response field: {field}"
                    )

            if analysis_data["priority"] not in [
                choice.value
                for choice in ComplaintAnalysis.Priority
            ]:
                raise ValueError("Invalid priority returned by AI.")

            if not isinstance(
                analysis_data["extracted_entities"], dict
            ):
                raise ValueError("Invalid extracted entities format.")

            confidence = float(analysis_data["confidence"])

            if not 0 <= confidence <= 1:
                raise ValueError("Invalid confidence value.")

            text_fields = [
                "category",
                "subcategory",
                "intent",
                "issue_description",
                "sentiment",
                "summary",
                "root_cause",
                "suggested_solution"
            ]

            if not all(
                isinstance(analysis_data[field], str)
                for field in text_fields
            ):
                raise ValueError("Invalid text fields in AI response.")

            if not analysis_data["issue_description"].strip():
                raise ValueError("Issue description cannot be empty.")

            if not analysis_data["summary"].strip():
                raise ValueError("Summary cannot be empty.")

            response_time = int(
                (time.monotonic() - start_time) * 1000
            )

            external_complaint_id = (
                conversation.external_complaint_id
            )

            with transaction.atomic():

                analysis = ComplaintAnalysis.objects.create(
                    conversation=conversation,
                    external_complaint_id=external_complaint_id,
                    ai_interaction=ai_interaction,
                    category=analysis_data["category"],
                    subcategory=analysis_data["subcategory"],
                    intent=analysis_data["intent"],
                    issue_description=analysis_data["issue_description"],
                    priority_recommendation=analysis_data["priority"],
                    sentiment=analysis_data["sentiment"],
                    extracted_entities=analysis_data["extracted_entities"],
                    confidence=confidence,
                    status=ComplaintAnalysis.Status.COMPLETED
                )

                summary = ComplaintSummary.objects.create(
                    conversation=conversation,
                    analysis=analysis,
                    external_complaint_id=external_complaint_id,
                    summary_text=analysis_data["summary"],
                    structured_summary={
                        "root_cause": analysis_data["root_cause"],
                        "suggested_solution": analysis_data["suggested_solution"],
                        "category": analysis_data["category"],
                        "subcategory": analysis_data["subcategory"],
                        "intent": analysis_data["intent"],
                        "sentiment": analysis_data["sentiment"],
                        "extracted_entities": analysis_data["extracted_entities"],
                        "confidence": confidence
                    },
                    recommended_priority=analysis_data["priority"],
                    status=ComplaintSummary.Status.GENERATED
                )

                # Queue the summary for .NET only when a valid
                # numeric complaint ID is available.
                if external_complaint_id and str(
                    external_complaint_id
                ).isdigit():

                    complaint_id = int(external_complaint_id)

                    outbox_payload = {
                        "complaint_id": complaint_id,
                        "summary_data": {
                            "issueSummary": summary.summary_text,
                            "rootCause": analysis_data["root_cause"],
                            "suggestedSolution": analysis_data["suggested_solution"],
                            "priority": analysis_data["priority"],
                            "category": analysis_data["category"]
                        }
                    }

                    IntegrationOutbox.objects.create(
                        event_type="complaint.summary.generated",
                        idempotency_key=(
                            f"complaint-summary-{complaint_id}"
                        ),
                        payload=outbox_payload,
                        status=IntegrationOutbox.Status.PENDING
                    )

                ai_interaction.output_payload = analysis_data
                ai_interaction.status = AIInteraction.Status.SUCCESS
                ai_interaction.response_time_ms = response_time

                ai_interaction.save(update_fields=[
                    "output_payload",
                    "status",
                    "response_time_ms"
                ])

            return {
                "success": True,
                "analysis_id": str(analysis.id),
                "summary_id": str(summary.id),
                "outbox_created": bool(
                    external_complaint_id
                    and str(external_complaint_id).isdigit()
                ),
                "message": (
                    "Complaint analysis and summary generated successfully."
                )
            }

        except Exception as error:

            ai_interaction.status = AIInteraction.Status.FAILED
            ai_interaction.error_message = str(error)
            ai_interaction.response_time_ms = int(
                (time.monotonic() - start_time) * 1000
            )

            ai_interaction.save(update_fields=[
                "status",
                "error_message",
                "response_time_ms"
            ])

            raise

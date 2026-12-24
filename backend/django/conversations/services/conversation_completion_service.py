
from django.db import transaction
from django.utils import timezone

from conversations.models import Conversation, Message


class ConversationCompletionService:

    @staticmethod
    def complete_conversation(conversation_id):

        # Complete the conversation inside a database transaction.
        with transaction.atomic():

            conversation = (
                Conversation.objects
                .select_for_update()
                .get(id=conversation_id)
            )

            if conversation.status == Conversation.Status.FAILED:
                raise ValueError(
                    "A failed conversation cannot be completed."
                )

            if conversation.status == Conversation.Status.CREATED:
                raise ValueError(
                    "Conversation must be active before completion."
                )

            if conversation.status == Conversation.Status.ACTIVE:

                # Ensure there is conversation content to analyse.
                has_messages = (
                    Message.objects
                    .filter(conversation=conversation)
                    .exclude(role=Message.Role.SYSTEM)
                    .exists()
                )

                if not has_messages:
                    raise ValueError(
                        "Cannot complete a conversation without customer or AI messages."
                    )

                conversation.status = Conversation.Status.COMPLETED
                conversation.ended_at = timezone.now()

                conversation.save(
                    update_fields=[
                        "status",
                        "ended_at",
                        "updated_at"
                    ]
                )

            elif conversation.ended_at is None:

                conversation.ended_at = timezone.now()

                conversation.save(
                    update_fields=["ended_at", "updated_at"]
                )

        # Run AI analysis after the transaction has committed.
        # This avoids holding a database lock during the AI API call.
        from complaint_analysis.services.complaint_analysis_service import (
            ComplaintAnalysisService
        )

        analysis_result = (
            ComplaintAnalysisService.generate_analysis(
                conversation_id
            )
        )

        return {
            "success": True,
            "message": "Conversation completed and analysis processed successfully.",
            "conversation_id": str(conversation_id),
            "analysis": analysis_result
        }

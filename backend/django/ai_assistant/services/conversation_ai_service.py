
import time

from django.conf import settings
from django.db import transaction

from ai_assistant.models import AIInteraction, PromptTemplate
from ai_assistant.services.groq_service import GroqAIService
from conversations.models import Conversation, Message


class ConversationAIService:

    @staticmethod
    def generate_reply(conversation_id):

        conversation = Conversation.objects.get(id=conversation_id)

        if conversation.status != Conversation.Status.ACTIVE:
            raise ValueError("Conversation is not active.")

        prompt = PromptTemplate.objects.filter(
            task_type="it_support",
            is_active=True
        ).order_by("-version").first()

        if not prompt:
            raise ValueError("No active IT support prompt found.")

        conversation_messages = Message.objects.filter(
            conversation=conversation
        ).order_by("sequence_number")

        messages = [
            {
                "role": "system",
                "content": prompt.system_prompt
            }
        ]

        for message in conversation_messages:
            if message.role in ["user", "assistant"]:
                messages.append({
                    "role": message.role,
                    "content": message.content
                })

        ai_interaction = AIInteraction.objects.create(
            conversation=conversation,
            prompt_template=prompt,
            provider="groq",
            model_name=settings.GROQ_MODEL,
            task_type="it_support",
            input_payload={"messages": messages},
            status=AIInteraction.Status.PENDING
        )

        start_time = time.monotonic()

        try:
            groq_service = GroqAIService()

            response = groq_service.generate_response(messages)

            if not response or not response.strip():
                raise ValueError("Groq returned an empty response.")

            with transaction.atomic():

                last_message = (
                    Message.objects
                    .filter(conversation=conversation)
                    .order_by("-sequence_number")
                    .first()
                )

                next_sequence = (
                    last_message.sequence_number + 1
                    if last_message else 1
                )

                assistant_message = Message.objects.create(
                    conversation=conversation,
                    role=Message.Role.ASSISTANT,
                    content=response.strip(),
                    message_type=Message.MessageType.TEXT,
                    sequence_number=next_sequence
                )

                ai_interaction.output_payload = {
                    "response": response.strip()
                }

                ai_interaction.status = AIInteraction.Status.SUCCESS
                ai_interaction.response_time_ms = int(
                    (time.monotonic() - start_time) * 1000
                )

                ai_interaction.save(update_fields=[
                    "output_payload",
                    "status",
                    "response_time_ms"
                ])

            return {
                "success": True,
                "message": "AI response generated successfully.",
                "assistant_message_id": assistant_message.id,
                "response": response.strip()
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

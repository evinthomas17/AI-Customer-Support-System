
from django.db import transaction

from conversations.models import Conversation, Message


class ConversationService:

    @staticmethod
    @transaction.atomic
    def initialize_conversation(conversation_id):

        conversation = (
            Conversation.objects
            .select_for_update()
            .get(id=conversation_id)
        )

        # Check whether the conversation is already initialized.
        if conversation.messages.exists():
            return {
                "success": True,
                "message": "Conversation is already initialized.",
                "conversation_id": str(conversation.id)
            }

        # Only CREATED conversations can be initialized.
        if conversation.status != Conversation.Status.CREATED:
            return {
                "success": False,
                "message": "Conversation is not in created status."
            }

        # Create the initial system message.
        Message.objects.create(
            conversation=conversation,
            role=Message.Role.SYSTEM,
            content=(
                "You are an AI IT support assistant. "
                "Help the customer troubleshoot their IT issue. "
                "Ask clear questions, provide step-by-step guidance, "
                "and keep responses concise and professional."
            ),
            message_type=Message.MessageType.TEXT,
            sequence_number=1
        )

        # Activate the conversation.
        conversation.status = Conversation.Status.ACTIVE
        conversation.save(
            update_fields=["status", "updated_at"]
        )

        return {
            "success": True,
            "message": "Conversation initialized successfully.",
            "conversation_id": str(conversation.id)
        }

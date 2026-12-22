
from django.db import transaction

from conversations.models import Conversation, Message


class MessageService:

    @staticmethod
    @transaction.atomic
    def add_customer_message(conversation_id, content):

        content = content.strip() if isinstance(content, str) else ""

        if not content:
            raise ValueError("Message content cannot be empty.")

        conversation = (
            Conversation.objects
            .select_for_update()
            .get(id=conversation_id)
        )

        if conversation.status != Conversation.Status.ACTIVE:
            raise ValueError("Conversation is not active.")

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

        message = Message.objects.create(
            conversation=conversation,
            role=Message.Role.USER,
            content=content,
            message_type=Message.MessageType.TEXT,
            sequence_number=next_sequence
        )

        return {
            "success": True,
            "message": "Customer message saved successfully.",
            "message_id": message.id,
            "sequence_number": message.sequence_number
        }

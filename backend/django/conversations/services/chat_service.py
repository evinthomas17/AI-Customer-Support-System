from conversations.services.message_service import MessageService
from ai_assistant.services.conversation_ai_service import ConversationAIService


class ChatService:

    @staticmethod
    def process_customer_message(conversation_id, content):

        customer_message = MessageService.add_customer_message(
            conversation_id,
            content
        )

        ai_response = ConversationAIService.generate_reply(
            conversation_id
        )

        return {
            "success": True,
            "message": "Conversation processed successfully.",
            "customer_message": customer_message,
            "ai_response": ai_response
        }
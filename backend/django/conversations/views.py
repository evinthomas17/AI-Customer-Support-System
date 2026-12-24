
from django.core.exceptions import ObjectDoesNotExist
from django.db import DatabaseError

from rest_framework.decorators import api_view, permission_classes
from rest_framework.response import Response
from rest_framework import status

from integrations.permissions import HasIntegrationSecret

from .serializers import (
    ChatMessageSerializer,
    ConversationCompletionSerializer
)

from .services.chat_service import ChatService
from .services.conversation_completion_service import (
    ConversationCompletionService
)


@api_view(["POST"])
@permission_classes([HasIntegrationSecret])
def customer_chat(request):

    serializer = ChatMessageSerializer(data=request.data)

    if not serializer.is_valid():
        return Response(
            {
                "success": False,
                "errors": serializer.errors
            },
            status=status.HTTP_400_BAD_REQUEST
        )

    try:
        result = ChatService.process_customer_message(
            conversation_id=serializer.validated_data["conversation_id"],
            content=serializer.validated_data["content"]
        )

        return Response(result, status=status.HTTP_200_OK)

    except ObjectDoesNotExist:
        return Response(
            {
                "success": False,
                "message": "Conversation not found."
            },
            status=status.HTTP_404_NOT_FOUND
        )

    except ValueError as error:
        return Response(
            {
                "success": False,
                "message": str(error)
            },
            status=status.HTTP_400_BAD_REQUEST
        )

    except DatabaseError:
        return Response(
            {
                "success": False,
                "message": "A database error occurred."
            },
            status=status.HTTP_500_INTERNAL_SERVER_ERROR
        )

    except Exception:
        return Response(
            {
                "success": False,
                "message": "An unexpected error occurred while processing the conversation."
            },
            status=status.HTTP_500_INTERNAL_SERVER_ERROR
        )


@api_view(["POST"])
@permission_classes([HasIntegrationSecret])
def complete_conversation(request):

    serializer = ConversationCompletionSerializer(data=request.data)

    if not serializer.is_valid():
        return Response(
            {
                "success": False,
                "errors": serializer.errors
            },
            status=status.HTTP_400_BAD_REQUEST
        )

    try:
        result = ConversationCompletionService.complete_conversation(
            conversation_id=serializer.validated_data["conversation_id"]
        )

        return Response(result, status=status.HTTP_200_OK)

    except ObjectDoesNotExist:
        return Response(
            {
                "success": False,
                "message": "Conversation not found."
            },
            status=status.HTTP_404_NOT_FOUND
        )

    except ValueError as error:
        return Response(
            {
                "success": False,
                "message": str(error)
            },
            status=status.HTTP_400_BAD_REQUEST
        )

    except DatabaseError:
        return Response(
            {
                "success": False,
                "message": "A database error occurred."
            },
            status=status.HTTP_500_INTERNAL_SERVER_ERROR
        )

    except Exception:
        return Response(
            {
                "success": False,
                "message": "An unexpected error occurred while completing the conversation."
            },
            status=status.HTTP_500_INTERNAL_SERVER_ERROR
        )

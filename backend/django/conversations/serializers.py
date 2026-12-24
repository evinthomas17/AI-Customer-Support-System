
from rest_framework import serializers


class ChatMessageSerializer(serializers.Serializer):

    conversation_id = serializers.UUIDField()

    content = serializers.CharField(
        required=True,
        allow_blank=False,
        trim_whitespace=True
    )


class ConversationCompletionSerializer(serializers.Serializer):

    conversation_id = serializers.UUIDField()

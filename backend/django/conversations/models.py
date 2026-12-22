import uuid
from django.db import models


class Conversation(models.Model):

    class Channel(models.TextChoices):
        VOICE = "voice", "Voice"
        CHAT = "chat", "Chat"

    class Status(models.TextChoices):
        CREATED = "created", "Created"
        ACTIVE = "active", "Active"
        COMPLETED = "completed", "Completed"
        FAILED = "failed", "Failed"

    id = models.UUIDField(
        primary_key=True,
        default=uuid.uuid4,
        editable=False
    )

    external_customer_id = models.CharField(max_length=100)
    external_complaint_id = models.CharField(
        max_length=100,
        null=True,
        blank=True
    )

    channel = models.CharField(
        max_length=20,
        choices=Channel.choices,
        default=Channel.VOICE
    )

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.CREATED
    )

    started_at = models.DateTimeField(null=True, blank=True)
    ended_at = models.DateTimeField(null=True, blank=True)

    metadata = models.JSONField(default=dict, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)
    updated_at = models.DateTimeField(auto_now=True)

    class Meta:
        db_table = "conversations_conversation"
        ordering = ["-created_at"]

    def __str__(self):
        return str(self.id)


class Message(models.Model):

    class Role(models.TextChoices):
        USER = "user", "User"
        ASSISTANT = "assistant", "Assistant"
        SYSTEM = "system", "System"

    class MessageType(models.TextChoices):
        TEXT = "text", "Text"
        TRANSCRIPT = "transcript", "Transcript"
        AUDIO = "audio", "Audio"

    id = models.BigAutoField(primary_key=True)

    conversation = models.ForeignKey(
        Conversation,
        on_delete=models.CASCADE,
        related_name="messages"
    )

    role = models.CharField(
        max_length=20,
        choices=Role.choices
    )

    content = models.TextField()

    message_type = models.CharField(
        max_length=20,
        choices=MessageType.choices,
        default=MessageType.TEXT
    )

    sequence_number = models.PositiveIntegerField()

    metadata = models.JSONField(default=dict, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "conversations_message"
        ordering = ["sequence_number"]
        constraints = [
            models.UniqueConstraint(
                fields=["conversation", "sequence_number"],
                name="unique_conversation_message_sequence"
            )
        ]

    def __str__(self):
        return f"{self.conversation_id} - {self.sequence_number}"

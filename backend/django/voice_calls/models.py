
import uuid

from django.db import models
from conversations.models import Conversation


class VoiceCall(models.Model):

    class Provider(models.TextChoices):
        EXOTEL = "exotel", "Exotel"

    class Direction(models.TextChoices):
        OUTBOUND = "outbound", "Outbound"
        INBOUND = "inbound", "Inbound"

    class Status(models.TextChoices):
        INITIATED = "initiated", "Initiated"
        RINGING = "ringing", "Ringing"
        ANSWERED = "answered", "Answered"
        COMPLETED = "completed", "Completed"
        FAILED = "failed", "Failed"
        BUSY = "busy", "Busy"
        NO_ANSWER = "no_answer", "No Answer"
        CANCELLED = "cancelled", "Cancelled"

    id = models.UUIDField(
        primary_key=True,
        default=uuid.uuid4,
        editable=False
    )

    conversation = models.ForeignKey(
        Conversation,
        on_delete=models.SET_NULL,
        null=True,
        blank=True,
        related_name="voice_calls"
    )

    external_customer_id = models.CharField(max_length=100)
    external_complaint_id = models.CharField(
        max_length=100,
        null=True,
        blank=True
    )

    provider = models.CharField(
        max_length=20,
        choices=Provider.choices,
        default=Provider.EXOTEL
    )

    exotel_call_sid = models.CharField(
        max_length=150,
        unique=True,
        null=True,
        blank=True
    )

    from_number = models.CharField(max_length=20)
    to_number = models.CharField(max_length=20)

    direction = models.CharField(
        max_length=20,
        choices=Direction.choices,
        default=Direction.OUTBOUND
    )

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.INITIATED
    )

    started_at = models.DateTimeField(null=True, blank=True)
    answered_at = models.DateTimeField(null=True, blank=True)
    ended_at = models.DateTimeField(null=True, blank=True)

    duration_seconds = models.PositiveIntegerField(
        null=True,
        blank=True
    )

    metadata = models.JSONField(default=dict, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "voice_calls_voicecall"
        ordering = ["-created_at"]
        indexes = [
            models.Index(fields=["external_customer_id"]),
            models.Index(fields=["external_complaint_id"]),
            models.Index(fields=["status", "created_at"]),
        ]

    def __str__(self):
        return f"{self.provider} - {self.id}"


class CallEvent(models.Model):

    voice_call = models.ForeignKey(
        VoiceCall,
        on_delete=models.CASCADE,
        related_name="events"
    )

    event_type = models.CharField(max_length=100)

    provider_event_id = models.CharField(
        max_length=150,
        null=True,
        blank=True
    )

    payload = models.JSONField(default=dict, blank=True)

    received_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "voice_calls_callevent"
        ordering = ["received_at"]
        constraints = [
            models.UniqueConstraint(
                fields=["provider_event_id"],
                condition=models.Q(provider_event_id__isnull=False),
                name="unique_voice_call_provider_event"
            )
        ]

    def __str__(self):
        return f"{self.voice_call_id} - {self.event_type}"

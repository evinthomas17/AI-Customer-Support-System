from django.db import models
from django.db.models import Q


class IntegrationEvent(models.Model):

    class Status(models.TextChoices):
        RECEIVED = "received", "Received"
        PROCESSING = "processing", "Processing"
        PROCESSED = "processed", "Processed"
        FAILED = "failed", "Failed"

    source = models.CharField(max_length=50)
    event_type = models.CharField(max_length=100)

    external_event_id = models.CharField(
        max_length=150,
        null=True,
        blank=True
    )

    payload = models.JSONField(default=dict, blank=True)

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.RECEIVED
    )

    received_at = models.DateTimeField(auto_now_add=True)
    processed_at = models.DateTimeField(null=True, blank=True)

    class Meta:
        db_table = "integrations_integrationevent"
        ordering = ["-received_at"]
        constraints = [
            models.UniqueConstraint(
                fields=["source", "external_event_id"],
                condition=Q(external_event_id__isnull=False),
                name="unique_integration_source_event"
            )
        ]
        indexes = [
            models.Index(fields=["source", "status"]),
            models.Index(fields=["event_type", "received_at"]),
        ]

    def __str__(self):
        return f"{self.source} - {self.event_type}"


class IntegrationOutbox(models.Model):

    class Status(models.TextChoices):
        PENDING = "pending", "Pending"
        PROCESSING = "processing", "Processing"
        SENT = "sent", "Sent"
        FAILED = "failed", "Failed"

    event_type = models.CharField(max_length=100)

    idempotency_key = models.CharField(
        max_length=150,
        unique=True
    )

    payload = models.JSONField(default=dict, blank=True)

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.PENDING
    )

    attempts = models.PositiveIntegerField(default=0)

    next_retry_at = models.DateTimeField(null=True, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)
    sent_at = models.DateTimeField(null=True, blank=True)

    class Meta:
        db_table = "integrations_integrationoutbox"
        ordering = ["created_at"]
        indexes = [
            models.Index(fields=["status", "next_retry_at"]),
        ]

    def __str__(self):
        return f"{self.event_type} - {self.status}"


class IntegrationLog(models.Model):

    class Direction(models.TextChoices):
        INBOUND = "inbound", "Inbound"
        OUTBOUND = "outbound", "Outbound"

    class Status(models.TextChoices):
        SUCCESS = "success", "Success"
        FAILED = "failed", "Failed"

    direction = models.CharField(
        max_length=20,
        choices=Direction.choices
    )

    endpoint = models.CharField(max_length=255)
    method = models.CharField(max_length=20)

    correlation_id = models.CharField(
        max_length=150,
        null=True,
        blank=True,
        db_index=True
    )

    request_status = models.PositiveSmallIntegerField(
        null=True,
        blank=True
    )

    response_payload = models.JSONField(
        null=True,
        blank=True
    )

    status = models.CharField(
        max_length=20,
        choices=Status.choices
    )

    error_message = models.TextField(null=True, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "integrations_integrationlog"
        ordering = ["-created_at"]
        indexes = [
            models.Index(fields=["direction", "status"]),
            models.Index(fields=["created_at"]),
        ]

    def __str__(self):
        return f"{self.direction} - {self.endpoint}"

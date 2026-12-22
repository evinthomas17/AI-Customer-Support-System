import uuid

from django.db import models
from conversations.models import Conversation
from complaint_analysis.models import ComplaintAnalysis


class ComplaintSummary(models.Model):

    class Status(models.TextChoices):
        PENDING = "pending", "Pending"
        GENERATED = "generated", "Generated"
        SENT = "sent", "Sent"
        FAILED = "failed", "Failed"

    id = models.UUIDField(
        primary_key=True,
        default=uuid.uuid4,
        editable=False
    )

    conversation = models.ForeignKey(
        Conversation,
        on_delete=models.CASCADE,
        related_name="complaint_summaries"
    )

    analysis = models.ForeignKey(
        ComplaintAnalysis,
        on_delete=models.PROTECT,
        related_name="summaries"
    )

    external_complaint_id = models.CharField(
        max_length=100,
        null=True,
        blank=True,
        db_index=True
    )

    summary_text = models.TextField()

    structured_summary = models.JSONField(default=dict, blank=True)

    recommended_priority = models.CharField(
        max_length=20,
        choices=ComplaintAnalysis.Priority.choices,
        null=True,
        blank=True
    )

    version = models.PositiveIntegerField(default=1)

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.PENDING
    )

    sent_to_dotnet_at = models.DateTimeField(null=True, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "summaries_complaintsummary"
        ordering = ["-created_at"]
        constraints = [
            models.UniqueConstraint(
                fields=["conversation", "version"],
                name="unique_conversation_summary_version"
            )
        ]

    def __str__(self):
        return f"Summary {self.id} - Version {self.version}"

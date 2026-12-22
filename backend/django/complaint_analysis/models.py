
import uuid

from django.db import models
from conversations.models import Conversation
from ai_assistant.models import AIInteraction


class ComplaintAnalysis(models.Model):

    class Priority(models.TextChoices):
        LOW = "low", "Low"
        MEDIUM = "medium", "Medium"
        HIGH = "high", "High"
        CRITICAL = "critical", "Critical"

    class Status(models.TextChoices):
        PENDING = "pending", "Pending"
        COMPLETED = "completed", "Completed"
        FAILED = "failed", "Failed"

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
        related_name="complaint_analyses"
    )

    external_complaint_id = models.CharField(
        max_length=100,
        null=True,
        blank=True,
        db_index=True
    )

    ai_interaction = models.ForeignKey(
        AIInteraction,
        on_delete=models.SET_NULL,
        null=True,
        blank=True,
        related_name="complaint_analyses"
    )

    category = models.CharField(max_length=100, blank=True)
    subcategory = models.CharField(max_length=100, blank=True)
    intent = models.CharField(max_length=100, blank=True)

    issue_description = models.TextField()

    priority_recommendation = models.CharField(
        max_length=20,
        choices=Priority.choices,
        null=True,
        blank=True
    )

    sentiment = models.CharField(max_length=50, blank=True)

    extracted_entities = models.JSONField(default=dict, blank=True)

    confidence = models.FloatField(null=True, blank=True)

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.PENDING
    )

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "complaint_analysis_complaintanalysis"
        ordering = ["-created_at"]

    def __str__(self):
        return f"Complaint Analysis - {self.id}"

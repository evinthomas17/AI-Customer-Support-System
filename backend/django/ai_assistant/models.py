
from django.db import models
from conversations.models import Conversation


class PromptTemplate(models.Model):

    name = models.CharField(max_length=150)
    task_type = models.CharField(max_length=50)
    version = models.PositiveIntegerField(default=1)
    system_prompt = models.TextField()
    is_active = models.BooleanField(default=True)

    created_at = models.DateTimeField(auto_now_add=True)
    updated_at = models.DateTimeField(auto_now=True)

    class Meta:
        db_table = "ai_assistant_prompttemplate"
        ordering = ["name", "-version"]
        constraints = [
            models.UniqueConstraint(
                fields=["name", "version"],
                name="unique_prompt_template_version"
            )
        ]

    def __str__(self):
        return f"{self.name} v{self.version}"


class AIInteraction(models.Model):

    class Status(models.TextChoices):
        PENDING = "pending", "Pending"
        SUCCESS = "success", "Success"
        FAILED = "failed", "Failed"

    conversation = models.ForeignKey(
        Conversation,
        on_delete=models.SET_NULL,
        null=True,
        blank=True,
        related_name="ai_interactions"
    )

    prompt_template = models.ForeignKey(
        PromptTemplate,
        on_delete=models.SET_NULL,
        null=True,
        blank=True,
        related_name="ai_interactions"
    )

    provider = models.CharField(max_length=50)
    model_name = models.CharField(max_length=100)
    task_type = models.CharField(max_length=50)

    input_payload = models.JSONField(default=dict)
    output_payload = models.JSONField(default=dict)

    input_tokens = models.PositiveIntegerField(null=True, blank=True)
    output_tokens = models.PositiveIntegerField(null=True, blank=True)

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.PENDING
    )

    error_message = models.TextField(null=True, blank=True)
    response_time_ms = models.PositiveIntegerField(null=True, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "ai_assistant_aiinteraction"
        ordering = ["-created_at"]
        indexes = [
            models.Index(fields=["provider", "status"]),
            models.Index(fields=["task_type", "created_at"]),
        ]

    def __str__(self):
        return f"{self.provider} - {self.task_type}"


import uuid

from django.db import models
from conversations.models import Conversation, Message
from voice_calls.models import VoiceCall


class SpeechProcessingJob(models.Model):

    class TaskType(models.TextChoices):
        STT = "stt", "Speech to Text"
        TTS = "tts", "Text to Speech"

    class Provider(models.TextChoices):
        WHISPER = "whisper", "Whisper"
        PIPER = "piper", "Piper"

    class Status(models.TextChoices):
        PENDING = "pending", "Pending"
        PROCESSING = "processing", "Processing"
        COMPLETED = "completed", "Completed"
        FAILED = "failed", "Failed"

    id = models.UUIDField(
        primary_key=True,
        default=uuid.uuid4,
        editable=False
    )

    conversation = models.ForeignKey(
        Conversation,
        on_delete=models.CASCADE,
        related_name="speech_jobs"
    )

    voice_call = models.ForeignKey(
        VoiceCall,
        on_delete=models.SET_NULL,
        null=True,
        blank=True,
        related_name="speech_jobs"
    )

    task_type = models.CharField(
        max_length=10,
        choices=TaskType.choices
    )

    provider = models.CharField(
        max_length=20,
        choices=Provider.choices
    )

    status = models.CharField(
        max_length=20,
        choices=Status.choices,
        default=Status.PENDING
    )

    input_file = models.FileField(
        upload_to="speech/input/",
        null=True,
        blank=True
    )

    output_file = models.FileField(
        upload_to="speech/output/",
        null=True,
        blank=True
    )

    error_message = models.TextField(null=True, blank=True)

    started_at = models.DateTimeField(null=True, blank=True)
    completed_at = models.DateTimeField(null=True, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "speech_processing_speechprocessingjob"
        ordering = ["-created_at"]
        indexes = [
            models.Index(fields=["task_type", "status"]),
            models.Index(fields=["conversation", "created_at"]),
        ]

    def __str__(self):
        return f"{self.task_type} - {self.id}"


class Transcript(models.Model):

    processing_job = models.ForeignKey(
        SpeechProcessingJob,
        on_delete=models.CASCADE,
        related_name="transcripts"
    )

    conversation = models.ForeignKey(
        Conversation,
        on_delete=models.CASCADE,
        related_name="transcripts"
    )

    message = models.ForeignKey(
        Message,
        on_delete=models.SET_NULL,
        null=True,
        blank=True,
        related_name="transcripts"
    )

    transcript_text = models.TextField()
    language = models.CharField(max_length=20, blank=True)

    confidence = models.FloatField(null=True, blank=True)

    created_at = models.DateTimeField(auto_now_add=True)

    class Meta:
        db_table = "speech_processing_transcript"
        ordering = ["created_at"]

    def __str__(self):
        return f"Transcript {self.id}"

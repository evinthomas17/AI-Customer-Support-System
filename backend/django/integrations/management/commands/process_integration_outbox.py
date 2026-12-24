
import logging

from datetime import timedelta

from django.core.management.base import BaseCommand
from django.db import transaction
from django.db.models import Q
from django.utils import timezone

from integrations.models import IntegrationOutbox, IntegrationLog
from integrations.services.dotnet_client import DotNetIntegrationClient
from summaries.models import ComplaintSummary


logger = logging.getLogger(__name__)


class Command(BaseCommand):
    help = "Process pending Django integration outbox events."

    MAX_ATTEMPTS = 5
    PROCESSING_LEASE_MINUTES = 5

    def handle(self, *args, **options):
        processed = 0

        while True:
            event = self._claim_event()

            if event is None:
                break

            self._process_event(event)
            processed += 1

        self.stdout.write(
            self.style.SUCCESS(
                f"Outbox processing finished. Events processed: {processed}"
            )
        )

    def _claim_event(self):
        now = timezone.now()

        with transaction.atomic():
            event = (
                IntegrationOutbox.objects
                .select_for_update()
                .filter(
                    Q(
                        status=IntegrationOutbox.Status.PENDING,
                        next_retry_at__isnull=True
                    )
                    | Q(
                        status=IntegrationOutbox.Status.PENDING,
                        next_retry_at__lte=now
                    )
                    | Q(
                        status=IntegrationOutbox.Status.PROCESSING,
                        next_retry_at__lte=now
                    )
                )
                .order_by("created_at")
                .first()
            )

            if event is None:
                return None

            event.status = IntegrationOutbox.Status.PROCESSING
            event.next_retry_at = (
                now + timedelta(minutes=self.PROCESSING_LEASE_MINUTES)
            )

            event.save(update_fields=["status", "next_retry_at"])

            return event

    def _process_event(self, event):
        try:
            if event.event_type != "complaint.summary.generated":
                raise ValueError(
                    f"Unsupported event type: {event.event_type}"
                )

            payload = event.payload

            complaint_id = payload.get("complaint_id")
            summary_data = payload.get("summary_data")

            if not isinstance(complaint_id, int) or complaint_id <= 0:
                raise ValueError("Invalid complaint ID in outbox payload.")

            if not isinstance(summary_data, dict):
                raise ValueError("Invalid summary data in outbox payload.")

            response = DotNetIntegrationClient.send_complaint_summary(
                complaint_id,
                summary_data
            )

            now = timezone.now()

            with transaction.atomic():
                event.status = IntegrationOutbox.Status.SENT
                event.sent_at = now
                event.next_retry_at = None

                event.save(
                    update_fields=[
                        "status",
                        "sent_at",
                        "next_retry_at"
                    ]
                )

                ComplaintSummary.objects.filter(
                    external_complaint_id=str(complaint_id)
                ).update(
                    status=ComplaintSummary.Status.SENT,
                    sent_to_dotnet_at=now
                )

                IntegrationLog.objects.create(
                    direction="outbound",
                    endpoint=f"/api/ComplaintSummary/{complaint_id}",
                    method="POST",
                    correlation_id=event.idempotency_key,
                    request_status=200,
                    response_payload=response,
                    status="success",
                    error_message=""
                )

            self.stdout.write(
                self.style.SUCCESS(
                    f"Successfully sent complaint {complaint_id} summary."
                )
            )

        except Exception as exc:
            self._handle_failure(event, exc)

    def _handle_failure(self, event, exc):
        attempts = event.attempts + 1
        now = timezone.now()

        if attempts >= self.MAX_ATTEMPTS:
            new_status = IntegrationOutbox.Status.FAILED
            next_retry_at = None
        else:
            new_status = IntegrationOutbox.Status.PENDING
            retry_delay = 2 ** attempts
            next_retry_at = now + timedelta(seconds=retry_delay)

        with transaction.atomic():
            event.attempts = attempts
            event.status = new_status
            event.next_retry_at = next_retry_at

            event.save(
                update_fields=[
                    "attempts",
                    "status",
                    "next_retry_at"
                ]
            )

            IntegrationLog.objects.create(
                direction="outbound",
                endpoint="/api/ComplaintSummary/",
                method="POST",
                correlation_id=event.idempotency_key,
                request_status=0,
                response_payload={},
                status="failed",
                error_message=str(exc)
            )

        logger.exception(
            "Outbox event %s failed on attempt %s.",
            event.id,
            attempts
        )

        self.stderr.write(
            self.style.ERROR(
                f"Outbox event {event.id} failed: {exc}"
            )
        )

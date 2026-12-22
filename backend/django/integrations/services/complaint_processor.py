
from django.db import transaction
from django.utils import timezone

from integrations.models import IntegrationEvent
from conversations.models import Conversation


class ComplaintEventService:

    @staticmethod
    def process_event(event_id):

        try:
            with transaction.atomic():

                event = (
                    IntegrationEvent.objects
                    .select_for_update()
                    .get(id=event_id)
                )

                if event.status == IntegrationEvent.Status.PROCESSED:
                    return {
                        "success": True,
                        "message": "Event already processed."
                    }

                if event.status != IntegrationEvent.Status.RECEIVED:
                    return {
                        "success": False,
                        "message": "Event is not eligible for processing."
                    }

                if (
                    event.source != "dotnet"
                    or event.event_type != "complaint.created"
                ):
                    raise ValueError("Unsupported integration event.")

                event.status = IntegrationEvent.Status.PROCESSING
                event.save(update_fields=["status"])

                payload = event.payload

                if not isinstance(payload, dict):
                    raise ValueError("Invalid event payload.")

                complaint_id = payload.get("complaint_id")
                customer_id = payload.get("customer_id")

                if (
                    not isinstance(complaint_id, (str, int))
                    or isinstance(complaint_id, bool)
                    or not str(complaint_id).strip()
                ):
                    raise ValueError("Valid complaint ID is required.")

                if (
                    not isinstance(customer_id, (str, int))
                    or isinstance(customer_id, bool)
                    or not str(customer_id).strip()
                ):
                    raise ValueError("Valid customer ID is required.")

                complaint_id = str(complaint_id).strip()
                customer_id = str(customer_id).strip()

                if len(complaint_id) > 100 or len(customer_id) > 100:
                    raise ValueError("Complaint or customer ID is too long.")

                conversation, created = Conversation.objects.get_or_create(
                    external_complaint_id=complaint_id,
                    defaults={
                        "external_customer_id": customer_id,
                        "channel": Conversation.Channel.VOICE,
                        "status": Conversation.Status.CREATED,
                        "metadata": {
                            "source": event.source,
                            "integration_event_id": event.id
                        }
                    }
                )

                if conversation.external_customer_id != customer_id:
                    raise ValueError(
                        "Complaint is associated with a different customer."
                    )

                event.status = IntegrationEvent.Status.PROCESSED
                event.processed_at = timezone.now()
                event.save(update_fields=["status", "processed_at"])

                return {
                    "success": True,
                    "message": "Complaint event processed successfully.",
                    "conversation_id": str(conversation.id),
                    "conversation_created": created
                }

        except Exception:
            IntegrationEvent.objects.filter(
                id=event_id,
                status__in=[
                    IntegrationEvent.Status.RECEIVED,
                    IntegrationEvent.Status.PROCESSING
                ]
            ).update(status=IntegrationEvent.Status.FAILED)

            raise

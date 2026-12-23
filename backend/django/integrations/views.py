
import secrets

from django.conf import settings
from django.db import IntegrityError, transaction

from rest_framework import status
from rest_framework.decorators import api_view, permission_classes
from rest_framework.permissions import AllowAny
from rest_framework.response import Response

from .models import IntegrationEvent, IntegrationLog
from .services.complaint_processor import ComplaintEventService


@api_view(["POST"])
@permission_classes([AllowAny])
def receive_complaint_event(request):
    endpoint = request.path

    # Verify shared-secret authentication.
    configured_secret = settings.DOTNET_DJANGO_SHARED_SECRET
    received_secret = request.headers.get("X-Integration-Secret", "")

    if not configured_secret:
        return Response(
            {"error": "Integration authentication is not configured."},
            status=status.HTTP_503_SERVICE_UNAVAILABLE
        )

    if not secrets.compare_digest(configured_secret, received_secret):
        IntegrationLog.objects.create(
            direction=IntegrationLog.Direction.INBOUND,
            endpoint=endpoint,
            method=request.method,
            request_status=401,
            status=IntegrationLog.Status.FAILED,
            error_message="Invalid integration authentication."
        )

        return Response(
            {"error": "Unauthorized."},
            status=status.HTTP_401_UNAUTHORIZED
        )

    # Validate request payload.
    event_type = request.data.get("event_type")
    external_event_id = request.data.get("external_event_id")
    payload = request.data.get("payload")

    if (
        not isinstance(event_type, str)
        or not event_type.strip()
        or not isinstance(external_event_id, str)
        or not external_event_id.strip()
        or not isinstance(payload, dict)
    ):
        IntegrationLog.objects.create(
            direction=IntegrationLog.Direction.INBOUND,
            endpoint=endpoint,
            method=request.method,
            request_status=400,
            status=IntegrationLog.Status.FAILED,
            error_message="Invalid event payload."
        )

        return Response(
            {
                "error": (
                    "event_type, external_event_id and "
                    "an object-valued payload are required."
                )
            },
            status=status.HTTP_400_BAD_REQUEST
        )

    event_type = event_type.strip()
    external_event_id = external_event_id.strip()

    if len(event_type) > 100 or len(external_event_id) > 150:
        return Response(
            {"error": "Event fields exceed the permitted length."},
            status=status.HTTP_400_BAD_REQUEST
        )

    # Store the event with duplicate-event protection.
    try:
        with transaction.atomic():
            event, created = IntegrationEvent.objects.get_or_create(
                source="dotnet",
                external_event_id=external_event_id,
                defaults={
                    "event_type": event_type,
                    "payload": payload,
                    "status": IntegrationEvent.Status.RECEIVED
                }
            )

    except IntegrityError:
        event = IntegrationEvent.objects.get(
            source="dotnet",
            external_event_id=external_event_id
        )
        created = False

    response_data = {
        "event_id": event.id,
        "created": created,
    }

    # Automatically process newly received or previously unprocessed events.
    if event.status == IntegrationEvent.Status.RECEIVED:
        try:
            processing_result = ComplaintEventService.process_event(
                event.id
            )

            event.refresh_from_db()

            response_data["processing_status"] = event.status

            if processing_result.get("success"):
                response_data["message"] = (
                    "Complaint event received and processed successfully."
                )

                if processing_result.get("conversation_id"):
                    response_data["conversation_id"] = (
                        processing_result["conversation_id"]
                    )
            else:
                response_data["message"] = (
                    "Event received but processing was not completed."
                )

        except Exception as ex:
            event.refresh_from_db()

            response_data["message"] = (
                "Event received, but processing failed."
            )
            response_data["processing_status"] = event.status

            IntegrationLog.objects.create(
                direction=IntegrationLog.Direction.INBOUND,
                endpoint=endpoint,
                method=request.method,
                request_status=202,
                response_payload=response_data,
                status=IntegrationLog.Status.FAILED,
                error_message=str(ex)
            )

            return Response(
                response_data,
                status=status.HTTP_202_ACCEPTED
            )

    else:
        response_data["message"] = "Duplicate event received."
        response_data["processing_status"] = event.status

    # Record successful receipt.
    IntegrationLog.objects.create(
        direction=IntegrationLog.Direction.INBOUND,
        endpoint=endpoint,
        method=request.method,
        request_status=200 if not created else 202,
        response_payload=response_data,
        status=IntegrationLog.Status.SUCCESS
    )

    return Response(
        response_data,
        status=status.HTTP_200_OK if not created
        else status.HTTP_202_ACCEPTED
    )

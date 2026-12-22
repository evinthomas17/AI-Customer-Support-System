
import secrets

from django.conf import settings
from django.db import IntegrityError, transaction

from rest_framework import status
from rest_framework.decorators import api_view, permission_classes
from rest_framework.permissions import AllowAny
from rest_framework.response import Response

from .models import IntegrationEvent, IntegrationLog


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
        "message": (
            "Event received successfully."
            if created else "Duplicate event received."
        ),
        "event_id": event.id,
        "created": created
    }

    IntegrationLog.objects.create(
        direction=IntegrationLog.Direction.INBOUND,
        endpoint=endpoint,
        method=request.method,
        request_status=202 if created else 200,
        response_payload=response_data,
        status=IntegrationLog.Status.SUCCESS
    )

    return Response(
        response_data,
        status=status.HTTP_202_ACCEPTED if created
        else status.HTTP_200_OK
    )

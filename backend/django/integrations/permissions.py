import secrets

from django.conf import settings

from rest_framework.permissions import BasePermission
from rest_framework.exceptions import APIException, AuthenticationFailed

class IntegrationAuthenticationFailed(APIException):
    status_code = 401
    default_detail = "Unauthorized."
    default_code = "not_authenticated"


class HasIntegrationSecret(BasePermission):

    def has_permission(self, request, view):

        configured_secret = settings.DOTNET_DJANGO_SHARED_SECRET

        if not configured_secret:
            error = APIException(
                "Integration authentication is not configured."
            )
            error.status_code = 503
            raise error

        received_secret = request.headers.get(
            "X-Integration-Secret", ""
        )

        if not secrets.compare_digest(
            configured_secret,
            received_secret
        ):
            raise IntegrationAuthenticationFailed()

        return True
import requests

from django.conf import settings


class DotNetIntegrationClient:

    @staticmethod
    def send_complaint_summary(complaint_id, summary_data):

        base_url = settings.DOTNET_API_BASE_URL
        secret = settings.DOTNET_DJANGO_SHARED_SECRET

        if not base_url or not secret:
            raise ValueError(
                " .NET integration configuration is missing."
            )

        url = (
            f"{base_url.rstrip('/')}/api/ComplaintSummary/"
            f"{complaint_id}"
        )

        headers = {
            "X-Integration-Secret": secret,
            "Content-Type": "application/json"
        }

        response = requests.post(
            url,
            json=summary_data,
            headers=headers,
            timeout=30
        )

        response.raise_for_status()

        return response.json()
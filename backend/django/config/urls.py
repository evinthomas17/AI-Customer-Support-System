from django.contrib import admin
from django.urls import path, include

from rest_framework.response import Response
from rest_framework.decorators import api_view

from drf_spectacular.views import SpectacularAPIView
from django_scalar.views import scalar_viewer


@api_view(['GET'])
def api_root(request):
    return Response({
        "message": "AI Support System API is running.",
        "version": "v1",
        "status": "success"
    })


urlpatterns = [
    path('admin/', admin.site.urls),

    path('api/v1/', api_root, name='api-v1-root'),

    path('api/v1/integrations/', include('integrations.urls')),
    path('api/v1/conversations/', include('conversations.urls')),

    # OpenAPI schema
    path('api/schema/', SpectacularAPIView.as_view(), name='schema'),

    # Scalar API documentation
    path('api-docs/', scalar_viewer, name='scalar-viewer'),
]
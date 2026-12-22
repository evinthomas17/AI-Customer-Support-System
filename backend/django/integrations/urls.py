from django.urls import path

from . import views

urlpatterns = [
    path("complaints/",views.receive_complaint_event,name="receive-complaint-event"),
]

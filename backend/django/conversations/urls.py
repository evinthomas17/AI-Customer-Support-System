
from django.urls import path
from . import views

urlpatterns = [
    path("chat/", views.customer_chat, name="customer-chat"),
    path(
        "complete/",
        views.complete_conversation,
        name="complete-conversation"
    ),
]

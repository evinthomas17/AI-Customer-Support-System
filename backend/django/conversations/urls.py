from django.urls import path
from . import views

urlpatterns = [
    path("chat/",views.customer_chat, name="customer-chat"),
]
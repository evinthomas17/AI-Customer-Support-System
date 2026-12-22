
from django.conf import settings
from groq import Groq
from groq import (
    APIConnectionError,
    APIStatusError,
    RateLimitError,
)


class GroqAIService:
    """
    Handles communication with the Groq API.
    """

    def __init__(self):
        if not settings.GROQ_API_KEY:
            raise ValueError("Groq API key is not configured.")

        self.client = Groq(
            api_key=settings.GROQ_API_KEY,
            timeout=30.0,
            max_retries=2,
        )

        self.model = settings.GROQ_MODEL

    def generate_response(
        self,
        messages,
        temperature=0.3,
        max_tokens=1024,
    ):
        """
        Generate an AI response using Groq.
        """

        if not messages:
            raise ValueError("Messages cannot be empty.")

        try:
            completion = self.client.chat.completions.create(
                model=self.model,
                messages=messages,
                temperature=temperature,
                max_completion_tokens=max_tokens,
            )

            return completion.choices[0].message.content

        except RateLimitError as error:
            raise RuntimeError(
                "Groq API rate limit exceeded."
            ) from error

        except APIConnectionError as error:
            raise RuntimeError(
                "Unable to connect to Groq API."
            ) from error

        except APIStatusError as error:
            raise RuntimeError(
                f"Groq API request failed: {error.status_code}"
            ) from error

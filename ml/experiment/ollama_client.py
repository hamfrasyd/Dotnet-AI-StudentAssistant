"""HTTP-kommunikation med den lokale Ollama-server"""

from typing import Any

import requests

from .config import (
    CHAT_MODEL,
    CONNECT_TIMEOUT,
    CONTEXT_WINDOW,
    EMBEDDING_BATCH_SIZE,
    EMBEDDING_MODEL,
    MAX_OUTPUT_TOKENS,
    OLLAMA_URL,
    REQUEST_TIMEOUT,
    TEMPERATURE,
)


class OllamaError(RuntimeError):
    """Fejl fra den lokale modelserver, som kan vises til brugeren."""


class OllamaClient:
    """En lille klient til Ollamas JSON API, uden cloud-fallback eller tools."""

    def _send_request(self, method: str, endpoint: str, payload: dict[str, Any] | None = None) -> dict[str, Any]:
        """Send en forespørgsel og håndtér fælles netværks- og JSON-fejl."""
        try:
            with requests.Session() as session:
                # Ignorér proxy-indstillinger, og tillad ikke redirects væk fra localhost.
                session.trust_env = False
                response = session.request(
                    method, OLLAMA_URL + endpoint, json=payload,
                    timeout=(CONNECT_TIMEOUT, REQUEST_TIMEOUT), allow_redirects=False,
                )
        except requests.Timeout as error:
            raise OllamaError("Ollama svarede ikke i tide. Prøv en mindre model.") from error
        except requests.RequestException as error:
            raise OllamaError("Kan ikke kontakte Ollama på port 11434. Start Ollama.") from error

        if response.status_code == 404:
            raise OllamaError(f"Model eller endpoint mangler ({endpoint}). Kontrollér ollama list og version.")

        if response.status_code != 200:
            raise OllamaError(f"Ollama returnerede HTTP {response.status_code}: {response.text[:300]}")

        try:
            response_body = response.json()
        except ValueError as error:
            raise OllamaError("Ollama returnerede ikke gyldig JSON.") from error

        if not isinstance(response_body, dict):
            raise OllamaError("Uventet svarformat fra Ollama.")

        return response_body

    def validate_installed_models(self, require_embeddings: bool = True) -> list[str]:
        """GET /api/tags: kontrollér at de nødvendige modeller er installeret."""
        response_body = self._send_request("GET", "/api/tags")
        installed_models = response_body.get("models", [])

        if not isinstance(installed_models, list):
            raise OllamaError("Ollama returnerede en ugyldig modelliste.")

        installed_models = [model for model in installed_models if isinstance(model, dict)]
        installed_names: list[str] = [model.get("name") or model.get("model", "") for model in installed_models]
        required_models: list[str] = [CHAT_MODEL]

        if require_embeddings:
            required_models.append(EMBEDDING_MODEL)

        for model_name in required_models:
            if "cloud" in model_name.lower():
                raise OllamaError(f"{model_name} er ikke et lokalt model-tag.")

            # Ollama kan vise :latest, selv når konfigurationen ikke angiver et tag.
            accepted_names = (model_name, f"{model_name}:latest")
            matching_model = next((model for model in installed_models if model.get("name") in accepted_names or model.get("model") in accepted_names), None)

            if matching_model is None:
                raise OllamaError(f"Modellen {model_name} mangler. Kør: ollama pull {model_name}")

            is_remote_model = bool(matching_model.get("remote_model")) or bool(matching_model.get("remote_host"))

            if is_remote_model:
                raise OllamaError(f"{model_name} er en fjernmodel. Vælg en lokal model.")

        return installed_names

    def embed(self, texts: list[str]) -> list[list[float]]:
        """POST /api/embed: omdan tekst til vektorer i små batches."""
        embedding_vectors: list[list[float]] = []

        for batch_start in range(0, len(texts), EMBEDDING_BATCH_SIZE):
            text_batch = texts[batch_start:batch_start + EMBEDDING_BATCH_SIZE]
            request_body = {
                "model": EMBEDDING_MODEL,
                "input": text_batch,
                "truncate": False,
            }
            response_body = self._send_request("POST", "/api/embed", request_body)
            batch_embeddings = response_body.get("embeddings")

            has_expected_embeddings = isinstance(batch_embeddings, list) and len(batch_embeddings) == len(text_batch)

            if not has_expected_embeddings:
                raise OllamaError("Ollama returnerede ikke én embedding pr. tekst.")

            embedding_vectors.extend(batch_embeddings)

        return embedding_vectors

    def chat(self, system_prompt: str, user_prompt: str) -> str:
        """POST /api/chat: generér et svar med den eksisterende lokale LLM."""
        request_body = {
            "model": CHAT_MODEL,
            "stream": False,
            "messages": [
                {"role": "system", "content": system_prompt},
                {"role": "user", "content": user_prompt},
            ],
            "options": {
                "temperature": TEMPERATURE,
                "num_ctx": CONTEXT_WINDOW,
                "num_predict": MAX_OUTPUT_TOKENS,
            },
        }

        response_body = self._send_request("POST", "/api/chat", request_body)
        message = response_body.get("message", {})
        answer = message.get("content") if isinstance(message, dict) else None
        has_valid_answer = isinstance(answer, str) and bool(answer.strip())

        if not has_valid_answer:
            raise OllamaError("Den lokale model returnerede et tomt svar.")

        answer_text: str = answer.strip()

        return answer_text

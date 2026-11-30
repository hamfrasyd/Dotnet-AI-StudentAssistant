"""Lokal modeladgang: samme HTTP-principper som i undervisningens Week 4."""
import requests

from .config import (CHAT_MODEL, CONTEXT_WINDOW, EMBEDDING_MODEL,
                    OLLAMA_URL, REQUEST_TIMEOUT, TEMPERATURE, EMBEDDING_BATCH_SIZE, MAX_OUTPUT_TOKENS)


class ModelError(RuntimeError):
    """En forståelig fejl fra den lokale modelserver."""


class OllamaClient:
    """En lille klient til Ollama. Ingen værktøjer, cloud-API eller eksekvering."""

    def _request(self, method: str, endpoint: str, payload: dict | None = None) -> dict:
        # Ignorér proxy-indstillinger: forespørgsler skal blive på localhost.
        try:
            with requests.Session() as session:
                session.trust_env = False
                response = session.request(method, OLLAMA_URL + endpoint, json=payload,
                                           timeout=(5, REQUEST_TIMEOUT), allow_redirects=False)
        except requests.Timeout as error:
            raise ModelError("Ollama svarede ikke i tide. Prøv en mindre model.") from error
        except requests.RequestException as error:
            raise ModelError("Kan ikke kontakte Ollama på port 11434. Start Ollama.") from error
        if response.status_code == 404:
            raise ModelError(f"Model eller endpoint mangler ({endpoint}). Kontrollér ollama list og version.")
        if response.status_code != 200:
            raise ModelError(f"Ollama returnerede HTTP {response.status_code}: {response.text[:300]}")
        try:
            result = response.json()
        except ValueError as error:
            raise ModelError("Ollama returnerede ikke gyldig JSON.") from error
        if not isinstance(result, dict):
            raise ModelError("Uventet svarformat fra Ollama.")
        return result

    def check_models(self, require_embeddings: bool = True) -> list[str]:
        """Sanity check: GET /api/tags, som i undervisningen."""
        result = self._request("GET", "/api/tags")
        installed_models = [entry for entry in result.get("models", []) if isinstance(entry, dict)]
        names = [entry.get("name") or entry.get("model", "") for entry in installed_models]
        required_models = [CHAT_MODEL] + ([EMBEDDING_MODEL] if require_embeddings else [])
        # Ollama kan vise :latest i modelnavnet. Afvis cloud-tags og kendte fjernmodeller.
        for model_name in required_models:
            if "cloud" in model_name.lower():
                raise ModelError(f"{model_name} er ikke et lokalt model-tag.")
            matching_model = next((entry for entry in installed_models
                                   if entry.get("name") in (model_name, f"{model_name}:latest")
                                   or entry.get("model") in (model_name, f"{model_name}:latest")), None)
            if matching_model is None:
                raise ModelError(f"Modellen {model_name} mangler. Kør: ollama pull {model_name}")
            if matching_model.get("remote_model") or matching_model.get("remote_host"):
                raise ModelError(f"{model_name} er en fjernmodel. Vælg en lokal model.")
        return names

    def embed(self, texts: list[str]) -> list[list[float]]:
        """POST /api/embed: tekst til numeriske vektorer, i små batches."""
        vectors = []
        for start in range(0, len(texts), EMBEDDING_BATCH_SIZE):
            batch = texts[start:start + EMBEDDING_BATCH_SIZE]
            result = self._request("POST", "/api/embed", {
                "model": EMBEDDING_MODEL, "input": batch, "truncate": False,
            })
            embeddings = result.get("embeddings")
            if not isinstance(embeddings, list) or len(embeddings) != len(batch):
                raise ModelError("Ollama returnerede ikke én embedding pr. tekst.")
            vectors.extend(embeddings)
        return vectors

    def chat(self, system_prompt: str, user_prompt: str) -> str:
        """POST /api/chat: systemrolle og brugerrolle, derefter message.content."""
        result = self._request("POST", "/api/chat", {
            "model": CHAT_MODEL, "stream": False,
            "messages": [{"role": "system", "content": system_prompt},
                         {"role": "user", "content": user_prompt}],
            "options": {"temperature": TEMPERATURE, "num_ctx": CONTEXT_WINDOW,
                        "num_predict": MAX_OUTPUT_TOKENS},
        })
        message = result.get("message", {})
        answer = message.get("content") if isinstance(message, dict) else None
        if not isinstance(answer, str) or not answer.strip():
            raise ModelError("Den lokale model returnerede et tomt svar.")
        return answer.strip()

"""Forsøgets egen lille RAG-pipeline. Kun træningsdata bliver indekseret."""

from dataclasses import dataclass
import math
import re
from typing import Any

import numpy as np

from .config import REFERENCE_TOP_K
from .ollama_client import OllamaClient


# Ingen fast timeløn, testfacit, regressionsparametre eller værktøjer i prompten.
SYSTEM_PROMPT = (
    "Estimate the gross salary in DKK for a newly graduated software developer based on the number of hours worked.\n\n"
    "Use the supplied reference examples if available.\n\n"
    "Do not use external tools or execute code.\n\n"
    "Return exactly one finite number representing the estimated salary in DKK. Use a decimal point if needed."
)


@dataclass(frozen=True)
class Chunk:
    """Et uddrag af kendte observationer fra træningsdata."""

    text: str
    section: str
    chunk_id: str

    def get_embedding_text(self) -> str:
        """Brug samme repræsentation til embeddings og kontekst."""
        embedding_text = f"Salary examples | {self.section}\n{self.text}"

        return embedding_text


@dataclass(frozen=True)
class RetrievedChunk:
    """Et chunk med similarity for det aktuelle query."""

    chunk: Chunk
    similarity: float


def create_reference_chunks(training_rows: list[dict[str, str]]) -> list[Chunk]:
    """To kendte observationer pr. chunk, som i det oprindelige forsøg."""
    reference_chunks: list[Chunk] = []

    for index in range(0, len(training_rows), 2):
        selected_rows = training_rows[index:index + 2]
        reference_text = "\n".join(
            f"Hours worked: {row['hours_worked']}; gross salary: {row['salary_dkk']} DKK."
            for row in selected_rows
        )
        chunk = Chunk(
            text=reference_text,
            section=f"Data rows {index + 1}-{index + len(selected_rows)}",
            chunk_id=f"training:{index // 2 + 1:02d}",
        )

        reference_chunks.append(chunk)

    return reference_chunks


def normalize_embeddings(vectors: list[list[float]]) -> np.ndarray:
    """L2-normalisering: gør hver vektors længde til 1."""
    embedding_matrix = np.asarray(vectors, dtype=float)
    has_valid_embeddings = embedding_matrix.ndim == 2 and bool(embedding_matrix.size) and np.isfinite(embedding_matrix).all()

    if not has_valid_embeddings:
        raise ValueError("Embeddings skal være en endelig, ikke-tom matrix.")

    norms = np.linalg.norm(embedding_matrix, axis=1, keepdims=True)
    has_valid_norms = not np.any(norms == 0) and np.isfinite(norms).all()

    if not has_valid_norms:
        raise ValueError("Embedding har ugyldig længde.")

    normalized_embeddings = embedding_matrix / norms

    return normalized_embeddings


class VectorStore:
    """In-memory vector store over træningsreferencer; ingen kursusnoter eller testfacit."""

    def __init__(self, training_rows: list[dict[str, str]], ollama_client: OllamaClient):
        self.ollama_client = ollama_client
        self.chunks = create_reference_chunks(training_rows)

        embedding_texts = [chunk.get_embedding_text() for chunk in self.chunks]
        chunk_embeddings = ollama_client.embed(embedding_texts)
        self.normalized_embeddings = normalize_embeddings(chunk_embeddings)

        if len(self.normalized_embeddings) != len(self.chunks):
            raise ValueError("Antal embeddings stemmer ikke med antal referencechunks.")

    def retrieve_chunks(self, hours_worked: float) -> list[RetrievedChunk]:
        """Hent top-k chunks via semantisk similarity, ikke numerisk afstand."""
        query = f"Salary examples for {hours_worked} hours worked"
        query_embedding = self.ollama_client.embed([query])
        normalized_query_embedding = normalize_embeddings(query_embedding)[0]

        if normalized_query_embedding.size != self.normalized_embeddings.shape[1]:
            raise ValueError("Query og chunk-embeddings har forskellig dimension.")

        # Cosine = dot product, fordi begge sider allerede er L2-normaliserede.
        similarity_scores = np.clip(self.normalized_embeddings @ normalized_query_embedding, -1.0, 1.0)
        ranked_indices = sorted(range(len(self.chunks)), key=lambda index: -similarity_scores[index])

        # Alle referencechunks er relevante for denne opgave: ingen threshold.
        retrieved_chunks = [
            RetrievedChunk(self.chunks[index], float(similarity_scores[index]))
            for index in ranked_indices[:REFERENCE_TOP_K]
        ]

        return retrieved_chunks


def build_context(retrieved_chunks: list[RetrievedChunk]) -> str:
    """Nummerér kun de faktisk hentede referencechunks."""
    context = "\n\n".join(
        f"[{chunk_number}] training_data_KnownObservations.csv | {retrieved_chunk.chunk.chunk_id}\n{retrieved_chunk.chunk.get_embedding_text()}"
        for chunk_number, retrieved_chunk in enumerate(retrieved_chunks, 1)
    )

    return context


def parse_numeric_prediction(raw_answer: str) -> float:
    """Accepter ét endeligt tal; gæt ikke på lønnen ud fra fri tekst."""
    raw_answer = raw_answer.strip()

    if not re.fullmatch(r"[+-]?(?:\d+(?:[.,]\d+)?|[.,]\d+)", raw_answer):
        raise ValueError("LLM-svaret er ikke ét tal.")

    prediction = float(raw_answer.replace(",", "."))

    if not math.isfinite(prediction):
        raise ValueError("LLM-svaret er ikke et endeligt tal.")

    return prediction


def predict_salary_with_llm(ollama_client: OllamaClient, hours_worked: float, context: str) -> dict[str, Any]:
    """LLM får samme timetal som regressionen og kun eventuelle træningsreferencer."""
    prompt = f"Reference examples:\n{context}\n\nHours worked: {hours_worked}. Estimate gross salary in DKK."
    raw_answers: list[str] = []

    # Ét ekstra forsøg ved forkert format, uden feedback om facit eller regressionens svar.
    for _ in range(2):
        raw_answer = ollama_client.chat(SYSTEM_PROMPT, prompt)
        raw_answers.append(raw_answer)

        try:
            prediction = parse_numeric_prediction(raw_answer)
            prediction_result = {"prediction": prediction, "prompt": prompt, "raw_answers": raw_answers}

            return prediction_result
        except ValueError:
            continue

    prediction_result = {"prediction": None, "prompt": prompt, "raw_answers": raw_answers}

    return prediction_result

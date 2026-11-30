"""Forsøgets egen lille RAG-pipeline. Kun træningsdata bliver indekseret."""
from dataclasses import dataclass
import math
import re
import numpy as np
from .config import REFERENCE_TOP_K
from .ollama_client import OllamaClient

# Bevar den oprindelige numeriske prompt. Ingen adgang til tools eller regressionsmodel.
SYSTEM_PROMPT = (
    "Estimate fictional delivery cost in DKK from distance in km. "
    "Use reference examples if supplied. No tools or code. "
    "Return exactly one finite number, using a decimal point if needed."
)


@dataclass(frozen=True)
class ReferenceBlock:
    text: str
    section: str
    chunk_id: str

    @property
    def embedding_text(self) -> str:
        return f"Delivery cost examples | {self.section}\n{self.text}"


@dataclass(frozen=True)
class RetrievedReference:
    block: ReferenceBlock
    score: float


def create_reference_blocks(training_rows: list[dict[str, str]]) -> list[ReferenceBlock]:
    """To kendte observationer pr. blok, som i det oprindelige forsøg."""
    reference_blocks = []
    for index in range(0, len(training_rows), 2):
        selected_rows = training_rows[index:index + 2]
        reference_text = "\n".join(
            f"Distance: {row['distance_km']} km; delivery cost: {row['delivery_cost_dkk']} DKK."
            for row in selected_rows
        )
        reference_blocks.append(ReferenceBlock(
            reference_text, f"Data rows {index + 1}-{index + len(selected_rows)}", f"training:{index // 2 + 1:02d}"
        ))
    return reference_blocks


def normalize(vectors: list[list[float]]) -> np.ndarray:
    """L2-normalisering: gør hver vektors længde til 1."""
    matrix = np.asarray(vectors, dtype=float)
    if matrix.ndim != 2 or not matrix.size or not np.isfinite(matrix).all():
        raise ValueError("Embeddings skal være en endelig, ikke-tom matrix.")
    norms = np.linalg.norm(matrix, axis=1, keepdims=True)
    if np.any(norms == 0) or not np.isfinite(norms).all():
        raise ValueError("Embedding har ugyldig længde.")
    return matrix / norms


class ReferenceIndex:
    """In-memory indeks over træningsreferencer; ingen kursusnoter eller testfacit."""

    def __init__(self, training_rows: list[dict[str, str]], client: OllamaClient):
        self.client = client
        self.blocks = create_reference_blocks(training_rows)
        self.vectors = normalize(client.embed([block.embedding_text for block in self.blocks]))
        if len(self.vectors) != len(self.blocks):
            raise ValueError("Antal embeddings stemmer ikke med antal referenceblokke.")

    def retrieve(self, distance: float) -> list[RetrievedReference]:
        """Hent top-k blokke via semantisk similarity, ikke numerisk afstand."""
        query = f"Delivery cost examples for a distance of {distance} km"
        query_vector = normalize(self.client.embed([query]))[0]
        if query_vector.size != self.vectors.shape[1]:
            raise ValueError("Query og dokument-embeddings har forskellig dimension.")
        # Cosine = dot product, fordi begge sider allerede er L2-normaliserede.
        scores = np.clip(self.vectors @ query_vector, -1.0, 1.0)
        ranked_indices = sorted(range(len(self.blocks)), key=lambda index: -scores[index])
        # Alle referenceblokke er relevante her, så ingen similarity threshold anvendes.
        retrieved = [RetrievedReference(self.blocks[index], float(scores[index]))
                     for index in ranked_indices[:REFERENCE_TOP_K]]
        return retrieved


def format_context(references: list[RetrievedReference]) -> str:
    """Nummerér kun de faktisk hentede referenceblokke."""
    context = "\n\n".join(
        f"[{number}] training.csv | {reference.block.chunk_id}\n{reference.block.embedding_text}"
        for number, reference in enumerate(references, 1)
    )
    return context


def parse_prediction(raw_answer: str) -> float:
    """Accepter ét endeligt tal; gæt ikke på prisen ud fra fri tekst."""
    raw_answer = raw_answer.strip()
    if not re.fullmatch(r"[+-]?(?:\d+(?:[.,]\d+)?|[.,]\d+)", raw_answer):
        raise ValueError("LLM-svaret er ikke ét tal.")
    prediction = float(raw_answer.replace(",", "."))
    if not math.isfinite(prediction):
        raise ValueError("LLM-svaret er ikke et endeligt tal.")
    return prediction


def predict_with_llm(client: OllamaClient, distance: float, context: str) -> dict:
    """LLM får samme afstand som regressionen og kun eventuelle træningsreferencer."""
    prompt = f"Reference examples:\n{context}\n\nDistance: {distance} km. Estimate cost in DKK."
    raw_answers = []
    # Ét ekstra forsøg ved forkert format, uden feedback om facit eller regressionens svar.
    for _ in range(2):
        raw_answer = client.chat(SYSTEM_PROMPT, prompt)
        raw_answers.append(raw_answer)
        try:
            prediction = parse_prediction(raw_answer)
            return {"prediction": prediction, "prompt": prompt, "raw_answers": raw_answers}
        except ValueError:
            pass
    return {"prediction": None, "prompt": prompt, "raw_answers": raw_answers}

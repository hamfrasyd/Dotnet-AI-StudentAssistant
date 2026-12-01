"""Forsøgets egne indstillinger. Ingen afhængighed af .NET-applikationen."""
import os
from pathlib import Path

EXPERIMENT_DIRECTORY = Path(__file__).resolve().parent
DATA_DIRECTORY = EXPERIMENT_DIRECTORY / "data"
RESULTS_DIRECTORY = EXPERIMENT_DIRECTORY / "results"
OLLAMA_URL = "http://127.0.0.1:11434"
CHAT_MODEL = os.getenv("STUDENTASSISTANT_MODEL", "qwen2.5:7b")
EMBEDDING_MODEL = os.getenv("STUDENTASSISTANT_EMBEDDING_MODEL", "nomic-embed-text")
CONTEXT_WINDOW = 4096
TEMPERATURE = 0
CONNECT_TIMEOUT = 5
REQUEST_TIMEOUT = 180
EMBEDDING_BATCH_SIZE = 16
MAX_OUTPUT_TOKENS = 700
REFERENCE_TOP_K = 3  # Tre af de fire referencechunks i det eksisterende forsøg.

# Retrieval-Augmented Generation (RAG)

## RAG — definition og pipeline

RAG er ikke en særlig model, men et workflow omkring en model. Først findes relevante chunks ved retrieval; derefter tilføjes konteksten til modellen, som genererer svar. Retrieval afgør, hvilken kontekst modellen ser.

- **Ingestion** (forbereder indeks): documents → extract → chunk → embed → store.
- **Question flow** (bruger indeks): question → embed → retrieve (top-k) → context → model → answer.
- Starteren bruger PDF, TXT og MD som input, embeddings og Chroma til retrieval, samt en lokal model til svar.
- Efter ændring af dokumenter skal det lokale indeks genopbygges med `ingest.py` før spørgsmål (i custom-pakkerne).

*Kilde: `local_rag (1).pdf`, slide 1, 4, 7, 11.*

## Grounding og kildehenvisninger

- Besvar kun spørgsmål ud fra retrieved context.
- Hvis svaret ikke findes i konteksten, svar “I don’t know”.
- Vis simple referencer som `[1]` og `[2]`.
- God retrieval er vigtigere end selvsikker formulering.
- Test både et spørgsmål med svar i kilderne og et uden; kontrollér at sidstnævnte giver “I don’t know”.

Eksempel fra undervisningen:

- Question: What file types are supported?
- Retrieved chunks: `[1] ... PDF, TXT, MD ...` og `[2] ... supported input types ...`.
- Answer: The starter supports PDF, TXT, and MD. [1] [2]

*Kilde: `local_rag (1).pdf`, slide 5–6, 8, 12, 17.*

## Tre RAG-arkitekturer — samme mål, forskelligt ansvar

Alle tre undervisningspakker skal give grounded answers på spørgsmål om dokumenter. Forskellen er, hvor meget af RAG-pipelinen applikationen selv ejer.

| Pakke | Interface | Retrieval owner | Model access |
|---|---|---|---|
| 1 — Custom RAG CLI | Terminal | Egen Python-kode + Chroma | Ollama |
| 2 — Custom RAG Web | Browser + Flask | Samme Python RAG core + Chroma | Ollama |
| 3 — OpenWebUI Knowledge Web | Browser + backend | OpenWebUI Knowledge | OpenWebUI → model |

| Pakke | Filstruktur og ansvar |
|---|---|
| CLI | `docs/`, `ingest.py`, `chunking.py`, `rag_helpers.py`, `ask.py`; egen dokument-loading, chunking, embeddings, retrieval og model call. |
| Web | Samme RAG core, `app.py`, `templates/index.html`, `static/app.js`, `static/style.css`; tilføjer browser-UI, Flask API og JSON request/response. |
| OpenWebUI | `app.py`, `templates/index.html`, `static/app.js`, `.env`, OpenWebUI Knowledge; ingestion, retrieval og model selection flyttes til OpenWebUI. |

Websitet ændres kun lidt mellem pakke 2 og 3, men backend-arkitekturen og ansvarsfordelingen ændres. Egen RAG-kode og OpenWebUI-løsningen skal sammenlignes på kontrol versus integrationshastighed.

*Kilde: `local_rag (1).pdf`, slide 2–3, 13, 16–17.*

## Pakke 1 — Custom RAG CLI: installation og første kørsel

Forudsætning: Ollama er installeret. Hent kun modellerne ved behov:

```bash
ollama pull qwen3:4b
ollama pull embeddinggemma
python -m venv .venv
pip install -r requirements.txt
python ingest.py
python ask.py
```

Første mål er at reproducere den fungerende pakke på egen maskine, før den ændres. Test et supported og et unsupported question. Kilden viser oprettelse af venv, men ikke aktivering af den i dette eksempel.

### Øvelse: tilføj JSON-support

1. Find hvor supported file types håndteres (document loading).
2. Tilføj `.json`.
3. Læg et JSON-dokument i `docs/`.
4. Kør ingestion igen.
5. Stil et spørgsmål, hvis svar findes i JSON-filen.
6. Kontrollér fortsat “I don’t know” for unsupported questions.

JSON er velkendt og kræver ikke et tungt bibliotek; øvelsen tvinger udvikleren til at vælge, hvordan structured data bliver til tekst til retrieval. Overvej også repræsentation af nested JSON, så chunks bliver nyttige.

*Kilde: `local_rag (1).pdf`, slide 6–8.*

## Pakke 2 — Webchat med egen RAG core

Arkitektur: Browser (HTML + JS) → Flask `/api/chat` → RAG core `answer_question()` med Docs + Chroma → Ollama `/api/chat`. Svaret sendes tilbage som JSON til browseren.

End-to-end flow: `app.js` → POST `/api/chat` → `app.py` → `answer_question()` → JSON response → browser.

RAG-logikken er uændret i forhold til CLI. Browseren indeholder ikke dokumenter, embeddings eller retrieval-logik; det sker server-side. Der er tilføjet et browser-interface og en HTTP boundary.

### API-kontrakt tæt på Ollama

`POST /api/chat` request:

```json
{
  "model": "qwen3:4b",
  "stream": false,
  "messages": [
    {"role": "user", "content": "What does the doc say about ...?"}
  ]
}
```

Response (skematisk udsnit fra slide; `...` i citations er en placeholder, ikke gyldig JSON):

```jsonc
{
  "model": "qwen3:4b",
  "message": {
    "role": "assistant",
    "content": "... [1] [2]"
  },
  "citations": [ ... ],
  "grounded": true,
  "no_answer": false
}
```

Frontend sender almindelige `messages`, ikke en særlig RAG payload. Backend tilføjer `citations`, `grounded` og `no_answer` flags.

### Øvelse: website-pakken

- Konfigurér den udleverede pakke med erfaring fra CLI, start backend og åbn browser-chatbox.
- Test supported og unsupported questions; følg requesten fra `app.js` til `app.py`, RAG core og response.
- Tilføj om muligt `.json`-support. Overvej, hvor ændringen hører til, når RAG core er fælles.

*Kilde: `local_rag (1).pdf`, slide 9–12.*

## Pakke 3 — OpenWebUI Knowledge bag website

Arkitektur: Frontend → backend → OpenWebUI API → Knowledge retrieval + model → response. `app.js` → Flask backend → OpenWebUI API → Knowledge retrieval → model → response.

Egen kode ejer browser-UI, backend route, configuration og response handling. OpenWebUI ejer Knowledge Base, extraction/ingestion, embeddings, vector storage, retrieval behaviour, model selection og model connection. Backend skal stadig kende URL, API token, model og Knowledge/collection.

### Opsæt Knowledge Base

1. Åbn OpenWebUI → Workspace → Knowledge.
2. Opret Knowledge Base.
3. Tilføj/upload dokumenter, og vent på indeksering.
4. Attach Knowledge Base til modellen eller referér til den via API.

### API-kald med Knowledge collection

`POST /api/chat/completions` med `Authorization: Bearer <token>`.

```json
{
  "model": "selected-model",
  "messages": [
    {"role": "user", "content": "What does the document say?"}
  ],
  "files": [
    {"type": "collection", "id": "knowledge-id"}
  ]
}
```

Hold URL, token, model og Knowledge ID konfigurerbare. I pakke 2 kalder egen backend Chroma/retrieval og Ollama; i pakke 3 udfører OpenWebUI retrieval og model call.

### Øvelse: OpenWebUI-version

Konfigurér URL og API token, vælg model og Knowledge collection, start website-pakken, stil de samme supported og unsupported questions som i pakke 2. Identificér, hvad der ikke længere er i egen Python RAG code. Prøv egen Knowledge collection ved tid. Diskutér hvilken løsning giver mest kontrol, og hvilken er hurtigst at integrere.

*Kilde: `local_rag (1).pdf`, slide 13–17.*

## Mulige RAG-udvidelser

- Understøt PDF'er med billeder ved hjælp af OCR eller vision model.
- Tilføj filtyper: DOCX, HTML, CSV, JSON, source code, PowerPoint eller Excel.
- Upload frem for manuel kopiering til `docs/`.
- Document selector, metadata filters eller flere knowledge bases.
- Streaming responses, clickable citations eller bedre fejlbeskeder.

Vælg én relevant udvidelse (eller en selvdefineret); færdiggør og forklar den frem for at starte mange uafhængige ændringer. Importerede GGUF-modeller kan bruges gennem samme stack (terminal, API, OpenWebUI, website).

*Kilde: `local_rag (1).pdf`, slide 18–21.*

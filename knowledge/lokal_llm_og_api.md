# Lokale LLMs, API'er og modelværktøjer

## Lokal AI-stack og installation

- Ollama: lokal modelruntime og API. Installér Ollama (Windows nævnes i Week 2).
- OpenWebUI: brugergrænseflade og API til modeller. Installationsreference: https://docs.openwebui.com/.
- Kontrollér forbindelsen til den lokale model-backend, gør modellen synlig i OpenWebUI og kopier modelnavnet nøjagtigt.
- Model choice og configuration er en del af stacken. 4T's (Traits, Task, Tone, Target) bruges til at konfigurere modeladfærd.
- ComfyUI: lokal image-generation backend. Installér fra https://github.com/comfyanonymous/ComfyUI og forbind den med OpenWebUI, så billedworkflows kan testes fra samme UI/chat-layer. Materialet beskriver ikke konkrete installationskommandoer eller konfigurationsfelter.

*Kilder: `AI_Machine_Learning_week2_EK (1).pdf`, slide 13–14; `Local AI week 4 (1).pdf`, slide 1, 6–7, 12–14.*

## API-forbindelse og model discovery

At forbinde til en API betyder: kontakt den korrekte lokale port, list modeller som sanity check, send en chat-request og læs svaret i response JSON.

| | Ollama | OpenWebUI |
|---|---|---|
| Base URL | `http://localhost:11434` | `http://localhost:3000` |
| List modeller | `GET /api/tags` | `GET /api/models` |
| Godt svar | HTTP 200, JSON med `models`-array | HTTP 200, JSON-liste over modeller |
| Chat endpoint | `POST /api/chat` | `POST /api/chat/completions` |
| Svarfelt | `message.content` | `choices[0].message.content` |
| Authentication i eksemplet | Ingen headers/body ved list models | `Authorization: Bearer <YOUR_OPENWEBUI_API_KEY>` |

Kopiér modelnavn præcist inkl. eventuelt `:tag`. OpenWebUI kræver typisk en API key (Bearer token), som oprettes i UI settings og behandles som en hemmelighed. Ved OpenWebUI-modelopslag anvendes også `Content-Type: application/json`, ingen body.

*Kilde: `Local AI week 4 (1).pdf`, slide 2–4, 8–9.*

## Ollama chat API — request og response

`POST http://localhost:11434/api/chat` med `Content-Type: application/json`.

Request body:

```json
{
  "model": "gemma3",
  "messages": [
    {"role": "user", "content": "Give 3 bullet tips for clean code."}
  ],
  "stream": false
}
```

HTTP 200 response (eksempel):

```json
{
  "message": {
    "role": "assistant",
    "content": "..."
  },
  "done": true
}
```

Læs `message.content`. Med `"stream": false` modtages ét JSON-svar.

*Kilde: `Local AI week 4 (1).pdf`, slide 4–5.*

## OpenWebUI chat API — OpenAI-compatible shape

`POST http://localhost:3000/api/chat/completions` med headers:

```http
Authorization: Bearer <YOUR_OPENWEBUI_API_KEY>
Content-Type: application/json
```

Request body:

```json
{
  "model": "llama3.1",
  "messages": [
    {"role": "user", "content": "Explain REST APIs in 3 sentences."}
  ]
}
```

HTTP 200 response:

```json
{
  "choices": [
    {
      "message": {
        "role": "assistant",
        "content": "..."
      }
    }
  ]
}
```

Læs `choices[0].message.content`. OpenWebUI kan også håndtere Knowledge retrieval bag samme chat-endpoint (beskrevet i RAG-materialet).

*Kilder: `Local AI week 4 (1).pdf`, slide 8–10; `local_rag (1).pdf`, slide 15.*

## API troubleshooting

| Fejl | Diagnose og handling |
|---|---|
| Connection refused | Service kører ikke, eller forkert port (Ollama 11434). |
| HTTP 400 | Ugyldig JSON eller forkerte feltnavne. |
| HTTP 401/403 (OpenWebUI) | Manglende/ugyldig Authorization-header (Bearer token). |
| HTTP 404 | Forkert endpoint; kontrollér /api/chat eller /api/tags for Ollama; /api/models eller /api/chat/completions for OpenWebUI. |
| Model not found / unavailable | Kopiér modelnavnet præcist fra modellisten. |
| Timeout / slow response | Forøg klientens timeout, prøv mindre model; Ollama: `stream: false`. Langsom hardware/store modeller kan give timeout. |
| Streaming confusion (Ollama) | Sæt `"stream": false` for ét JSON-svar. |
| Empty output (OpenWebUI) | Læs `choices[0].message.content`. |
| HTTP 500 | Serverfejl; prøv igen, undersøg serverlogs, prøv enklere prompt/model. |

*Kilde: `Local AI week 4 (1).pdf`, slide 5, 10–11.*

## Importér GGUF-model til Ollama

Workflow: Hugging Face GGUF-fil → opret Modelfile → `ollama create` → `ollama run` → API-test. Den importerede model kan derefter bruges i terminal, via Ollama API, i OpenWebUI og i website-pakkerne.

`Modelfile`:

```text
FROM ./model.gguf
```

```bash
ollama create my-model -f Modelfile
ollama run my-model
curl http://localhost:11434/api/generate -d '{
  "model": "my-model",
  "prompt": "Say hello in one short sentence.",
  "stream": false
}'
```

*Kilde: `local_rag (1).pdf`, slide 18–20.*

## Distributed computing og lokale services

Week 9 bruger SETI@Home alene som eksempel på distributed computing. Slides stiller spørgsmål om betydningen af softwareudvikling, dataanalyse, distributed computing og lokale services. Et indlejret uddrag beskriver en detection blandt 12 milliarder som et kortvarigt overskud af energi ved en bestemt frekvens og himmelposition; det er et software-resultat, ikke i sig selv en fortolkning. Lokale LLMs fremhæves som potentielt vigtige fremover.

*Kilde: `Week9.pdf`, slide 1, 21.*

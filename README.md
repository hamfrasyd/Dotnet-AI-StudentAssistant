# StudentAssistant – LLM for Developers

En lokal studieassistent til studerende på LLM for Developers. Undervisningsmaterialet ligger i flere præsentationer, hvilket gør det tidskrævende at finde og forstå stoffet. StudentAssistant henter relevante undervisningsnoter med RAG og genererer et pædagogisk svar med en lokal LLM. Kilderne vises, så brugeren kan kontrollere svaret. Det obligatoriske ML-eksperiment er en separat Python-applikation.

**C# og Python er selvstændige.** De behøver ikke køre samtidig, og ingen af dem kalder den anden. Begge bruger samme lokale Ollama-server, men har separate data, prompts og retrieval-indekser.

## 1. Hurtig start

### Forudsætninger

Installer:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (SDK, ikke kun runtime) til C#-applikationen.
- [Python 3.12](https://www.python.org/downloads/) (3.11 kan også anvendes) til ML-eksperimentet.
- [Ollama](https://ollama.com/download) i en nyere version med `/api/embed`.
- En browser og diskplads til de lokale modeller. 7B kan være langsom på en computer med begrænset RAM; 3B er et alternativ (se afsnit 5).

Pak ZIP-filen ud. Åbn en terminal i den udpakkede `StudentAssistant/`-mappe, hvor `StudentAssistant.sln` ligger. Alle kommandoer starter her, medmindre andet står angivet.

Kontrollér installationen:

```powershell
dotnet --list-sdks
py -3.12 --version
ollama --version
```

På macOS/Linux anvendes `python3 --version` i stedet for `py -3.12`. Kontrollér, at .NET-listen viser en 10.0 SDK.

### Trin A – Start Ollama og hent modeller (fælles)

Start Ollama via appen. Hvis tjenesten ikke allerede kører, kør `ollama serve` i en separat terminal, som skal blive åben. Hvis porten allerede er i brug, kan Ollama allerede være startet; kontrollér `ollama list`.

```powershell
ollama pull qwen2.5:7b
ollama pull nomic-embed-text
ollama list
```

Modeldownload og dependency-installation kræver normalt internet. Selve inferencen og embeddings kører derefter lokalt. Brug de lokale model-tags, ikke cloud-tags. De to programmer bruger `http://127.0.0.1:11434`, ingen API-nøgle og ingen ekstern fallback. For yderligere at sikre lokal drift kan cloud-funktionalitet deaktiveres i Ollama-indstillingerne eller med `OLLAMA_NO_CLOUD=1` før serveren startes (se Ollamas dokumentation for jeres version).

### Trin B – Kør StudentAssistant (C#)

Fra repository-roden, på Windows, macOS eller Linux:

```sh
dotnet restore StudentAssistant.sln
dotnet build StudentAssistant.sln
dotnet run --project src/StudentAssistant.Web/StudentAssistant.Web.csproj
```

Åbn **http://127.0.0.1:5080** i browseren. Standard launch profile binder kun til loopback. Hvis porten er optaget, stop den eksisterende proces eller brug `dotnet run --project src/StudentAssistant.Web/StudentAssistant.Web.csproj -- --urls http://127.0.0.1:5081` og åbn den nye adresse.

Alternativt: åbn `StudentAssistant.sln` i en .NET 10-kompatibel Visual Studio-version, vælg `StudentAssistant.Web` som startup project og kør. Åbn adressen vist i terminalen.

Klik **Kontrollér Ollama og modeller**, aktivér RAG og stil f.eks. spørgsmålet: *Hvordan adskiller pakke 1, 2 og 3 sig i RAG-undervisningen?* Første RAG-spørgsmål bygger indekset i RAM. Senere forespørgsler genbruger det. LLM-svar kan være langsomme afhængigt af hardware.

For at stoppe webapplikationen, tryk `Ctrl+C` i terminalen. Ollama kan fortsat køre til Python-eksperimentet.

### Trin C – Kør ML-eksperimentet (Python)

Åbn en ny terminal i repository-roden. C#-applikationen behøver ikke være startet. Ollama skal køre.

**Windows (PowerShell):**

```powershell
cd ml
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
.\.venv\Scripts\python.exe -m experiment.run_experiment
```

For at inkludere den valgfrie LLM-baseline uden RAG (samme prompt, tomt referencefelt):

```powershell
.\.venv\Scripts\python.exe -m experiment.run_experiment --baseline
```

**macOS/Linux:**

```bash
cd ml
python3 -m venv .venv
./.venv/bin/python -m pip install -r requirements.txt
./.venv/bin/python -m experiment.run_experiment
```

Med baseline: `./.venv/bin/python -m experiment.run_experiment --baseline`.

Kommandoen skal køres fra `ml/`, så Python finder pakken `experiment`. Venv skal ikke aktiveres, når den specifikke Python-executable bruges. I PyCharm/VS Code: vælg Python-interpreter i `ml/.venv` og working directory `ml/`.

Efter en **fuldført** kørsel findes output i `ml/experiment/results/` (se afsnit 6). Brug ikke resultater fra en kørsel med `status: incomplete`. Der medfølger ikke opfundne LLM-resultater.

## 2. Projektstruktur og ansvar

```text
StudentAssistant/
├── StudentAssistant.sln
├── README.md
├── kravspecifikation.md
├── knowledge/                       # 8 oprindelige Markdown-noter
├── src/
│   └── StudentAssistant.Web/         # ét fysisk .NET-projekt
│       ├── Components/
│       │   ├── Pages/                # Blazor UI + code-behind
│       │   └── Shared/               # visning af hentede kilder
│       ├── Application/
│       │   ├── Handlers/             # use case, request/response
│       │   ├── ErrorHandling/        # OllamaException
│       │   ├── Ollama/
│       │   │   ├── OllamaClients/    # interface og HTTP-klient
│       │   │   └── DTOs/
│       │   │       ├── Chats/        # chat request/response og DTO'er
│       │   │       ├── Embeddings/   # embedding request/response
│       │   │       └── Models/       # model discovery-kontrakter
│       │   ├── Rag/
│       │   │   ├── Models/        # fælles chunk, embedding og score
│       │   │   ├── Knowledge/        # repository og retrieval-service
│       │   │   ├── Chunks/           # Markdown-aware chunking
│       │   │   └── Vector/           # cosine similarity og søgning i RAM
│       │   └── Prompts/              # 4T-systemprompt og kontekst
│       ├── Configuration/           # typed settings og DI-registrering
│       ├── wwwroot/                 # lokal CSS
│       ├── appsettings.json
│       └── Program.cs                # composition root / DI
└── ml/
    ├── requirements.txt
    └── experiment/
        ├── run_experiment.py                # koordinerer forsøgets fem trin
        ├── config.py                 # egne modelindstillinger
        ├── dataset.py                # features, targets, adskillelse
        ├── linear_regression.py      # model fitting, MSE, prediction
        ├── reference_rag.py          # referencechunks, retrieval, LLM-prediction
        ├── ollama_client.py           # lokal API-kommunikation
        ├── evaluation.py             # hold-out, AE, MAE, CSV, graf
        ├── data/                     # 3 syntetiske CSV-filer
        └── results/                  # resultater fra faktisk lokal kørsel
```

### Interne modeller og eksterne kontrakter

`Chunk` er den fælles model for tekst og metadata. `EmbeddedChunk` består af en reference til chunket og en numerisk vektor; `RetrievedChunk` består af samme chunk og en similarity-score. Der kopieres ikke metadata, og der anvendes ingen converter til identiske felter. Request og response for use casen forbliver separate. Ollamas JSON-kontrakter holdes for sig selv, med `DTO` i navnet på datamodeller som `ChatMessageDTO`; request/response beholder deres betydning. Dette er en bevidst forenkling af den tidligere boundary-model-regel.

### Kommunikation og dataflow

```mermaid
flowchart TD
  B[Browser] <--> W[Blazor Interactive Server]
  W --> A[AskQuestionHandler]
  A --> R[C# KnowledgeRetrievalService]
  K[Markdown-noter] --> R
  R --> C[C# OllamaClient]
  A --> C
  C <-->|Lokal HTTP / JSON| O[Ollama chat og embeddings]
  P[Python run_experiment.py] --> T[OLS-træning og prediction]
  P --> F[VectorStore]
  D[training_data_KnownObservations.csv] --> T
  D --> F
  F --> L[Python OllamaClient]
  L <-->|Lokal HTTP / JSON| O
  T --> E[Python evaluation.py]
  F --> E
  H[test_targets_HiddenUntilEvaluation.csv] --> E
```

C# bruger Blazor Interactive Server, .NET 10, HttpClient og System.Text.Json. Der er intet særskilt REST API til brugergrænsefladen og ingen Python-service. Interfaces anvendes ved dependency injection: `IOllamaClient`, `IKnowledgeRetrievalService`, `IKnowledgeRepository` og `IMarkdownChunker`. `Program.cs` delegerer registreringen til `Configuration/DependencyInjection/`: `SettingsServiceRegistration.cs`, `OllamaServiceRegistration.cs` og `ApplicationServiceRegistration.cs`. Hjælpeklasser som cosine similarity og den søgbare vektorsamling behøver ikke interfaces. Det fælles in-memory undervisningsindeks gemmer kun chunks og embeddings, ikke brugernes spørgsmål. UI-tilstand ligger i den enkelte Blazor-forbindelse.

Python bruger scikit-learn, NumPy, Requests og Matplotlib. Ingen Streamlit eller .NET-afhængighed. De to sprog har lidt overlappende API/retrieval-logik. Det er et bevidst kompromis: ingen ekstra service, ingen data-leakage gennem et fælles indeks, enkel afvikling og fagligt synlige beregninger.

C# bruger Markdig til Markdown-svar og HtmlSanitizer til at tillade en lille mængde formatering uden aktiv HTML, link-attributter eller billeder. LLM-output er ikke betroet indhold. Ingen eksterne frontend-ressourcer er nødvendige under drift.

## 3. RAG og Prompt Engineering

### Ingestion

1. `MarkdownKnowledgeRepository` læser de lokale `.md`-filer i `knowledge/` (uden netadgang).
2. `MarkdownChunker` opdeler først efter overskrifter, uden at tolke `#` i fenced code som overskrifter. Lange afsnit opdeles derefter i 900 tegn med op til 120 tegn overlap.
3. `Chunk` gemmer filnavn, emne, overskrift, chunk-ID og eksplicitte kildelinjer fra samme sektion. Ingen slidehenvisninger opfindes.
4. `OllamaClient` kalder `POST /api/embed` i batches med `nomic-embed-text`.
5. `VectorStore` gemmer L2-normaliserede embeddings i RAM. Ingen ekstern vektordatabase.

### Question flow

`AskQuestionHandler` validerer input, kalder `GET /api/tags` for at kontrollere modeller, og henter ved RAG den relevante kontekst fra `KnowledgeRetrievalService`.

Query-embedding sammenlignes med dokument-embeddings gennem cosine similarity. I `CosineSimilarity.cs` normaliseres vektorer ved at dividere hver komponent med vektorens længde. Dot product af de normaliserede vektorer er cosine similarity:

`cos(A,B) = (A·B) / (||A|| ||B||)`

Emnefilteret begrænser kandidaterne til én fil, hvis brugeren vælger det. Kun chunks over eller lig threshold beholdes; højst top-k 4 sendes til modellen. Ingen relevante chunks → no-answer uden chatkald. Ellers kombineres nummererede kilder og spørgsmål med 4T-systemprompten og sendes til `POST /api/chat`. Svaret og præcis de hentede kilder vises.

De fire T'er ligger i `StudyAssistantPrompt.cs`: **Traits** (præcis, kritisk, pædagogisk), **Task** (forklar/repetér pensum), **Tone** (kort og fagligt dansk), **Target** (kursets studerende). Promptens tekst er bevaret fra den forenklede version. Samme systemprompt anvendes med og uden RAG; kun kildefeltet ændres. Uden RAG vises en advarsel om generel viden. Der er ingen permanent historik.

### Knowledge base

Redigér eller tilføj `.md`-filer i repository-roden `knowledge/`. Klik **Genindlæs knowledge base**; indekset bygges igen ved næste RAG-spørgsmål. Ved almindelig udvikling læses originalerne direkte fra `../../knowledge` relativt til webprojektets content root; en publiceret version kan bruge den medkopierede `knowledge`-mappe. `Rag:KnowledgeDirectory` kan også sættes til en eksplicit sti. `Rag:BundledKnowledgeDirectory` er fallback-mappen, hvis kildemappen ikke findes. Genindlæsning nulstiller indekset, ikke Ollama.

## 4. Manuel demonstration til eksamen

Ingen automatiseret evaluering eller unit tests er med i projektet. Kør disse manuelle checks og gem faktiske svar/kilder til synopsis.

| Handling | Forventning |
|---|---|
| Spørg: Hvad er de fire T'er? | Fagligt svar med nummererede kilder. |
| Spørg: Hvordan adskiller pakke 1, 2 og 3 sig i RAG-undervisningen? | Kursusspecifikke afsnit fra RAG-noten. |
| Gentag det samme spørgsmål uden RAG. | Ingen kilder; sammenlign faktisk svar med RAG-svaret. |
| Spørg: Hvad er underviserens yndlingsfilm? | Ingen opdigtede oplysninger; no-answer når grundlag mangler. |
| Vælg RAG-noten som emne og stil RAG-spørgsmålet. | Alle kilder kommer fra den valgte fil. |
| Sæt threshold højt, fx 1, og prøv et spørgsmål. | Ingen kilder, hvis ingen score når grænsen. Genindstil bagefter. |
| Spørg tomt, stop Ollama eller vælg en manglende model. | Forståelig fejlbesked. Start Ollama igen efter testen. |
| Genindlæs knowledge base efter en noteændring. | Nyt indeks ved næste RAG-spørgsmål. |

Kontrollér relevansen af de faktiske chunks og om kilderne understøtter svaret. Brug samme model, spørgsmål og systemprompt med/uden RAG. Ved ingen kilder springes chatkaldet over, så dette er en no-answer-test, ikke en ren sammenligning af kontekstens effekt. Threshold er foreløbig; afprøv på flere supported og unsupported spørgsmål, og notér også falske afvisninger. Kildevisning og promptregler er ikke automatisk faktakontrol.

## 5. Konfiguration

C#: `src/StudentAssistant.Web/appsettings.json` er eneste sted med projektets standardværdier. `OllamaSettings` og `RagSettings` beskriver alene typerne; påkrævede indstillinger kontrolleres ved opstart. Blazors threshold-slider er en indstilling pr. forespørgsel, ikke en ny konfigurationskilde. Python: `ml/experiment/config.py`. Indstillinger er adskilt, men standarderne er ens for fælles modeller. Genstart C# efter konfigurationsændring; Python læser indstillinger ved start.

| Indstilling | C# | Python |
|---|---|---|
| Ollama endpoint | 127.0.0.1:11434 | 127.0.0.1:11434 |
| Chatmodel | qwen2.5:7b | qwen2.5:7b |
| Embedding-model | nomic-embed-text | nomic-embed-text |
| Temperature | 0 | 0 |
| Context window | 4096 | 4096 |
| Max output tokens | 700 | 700 |
| Request timeout | 180 sek. | 180 sek. |
| Batch size | 16 | 16 |
| Chunk size / overlap | 900 / 120 tegn | 2 observationer pr. blok |
| Top-k | 4 | 3 |
| Similarity threshold | 0,45 (UI-justerbar) | Ingen aktiv filtrering |

0,45 er den eksisterende, **ikke kalibrerede** værdi. Cosine-score er ikke sandsynligheden for sandhed. Ved ændring af embedding-model skal undervisningsindekset bygges igen. Den samme model skal bruges konsekvent gennem et sammenligningsforsøg.

Ved begrænset RAM kan man vælge en mindre lokal model. Hent først `ollama pull qwen2.5:3b`. C#: ændr `Ollama:ChatModel` i appsettings.json eller brug standard .NET-miljøvariablen `Ollama__ChatModel`. Python: sæt `STUDENTASSISTANT_MODEL` eller redigér config.py. Eksempel i PowerShell før start:

```powershell
$env:Ollama__ChatModel = 'qwen2.5:3b'
$env:STUDENTASSISTANT_MODEL = 'qwen2.5:3b'
```

På macOS/Linux: `export Ollama__ChatModel=qwen2.5:3b` og `export STUDENTASSISTANT_MODEL=qwen2.5:3b`.

## 6. ML-eksperiment: Lineær regression vs. lokal LLM + RAG

Forsøget forudsiger **bruttoløn i DKK for nyuddannede softwareudviklere ud fra antal arbejdstimer**. Datasættet er syntetisk: vi antager en underliggende timeløn på 253 kr. med små fiktive variationer. Dette er ikke dokumenteret lønstatistik, og modellen tager ikke højde for skat, pension, overarbejde eller andre individuelle lønvilkår. Feature er `hours_worked`, target er `salary_dkk`. `training_data_KnownObservations.csv` indeholder 8 observationer; `test_inputs_UnknownPredictionCases.csv` indeholder tre hold-out timetal (8, 18 og 32); `test_targets_HiddenUntilEvaluation.csv` indeholder syntetisk facit. Den antagne timeløn gives ikke til modellerne; de må selv udlede sammenhængen fra træningsobservationerne.

**Fem trin i `run_experiment.py`:**

1. Indlæs træningsdata og hold-out inputs. Kontrollér, at arbejdstimerne ikke overlapper. Facit indlæses ikke.
2. Træn lineær regression på træningsdata med `LinearRegression.fit()` i `linear_regression.py`. Vis coefficient, intercept og training MSE. Lav regressionens predictions på de tre inputs.
3. Byg referenceindeks i `reference_rag.py` udelukkende ud fra `training_data_KnownObservations.csv`. Fire chunks med to observationer hver, embeddings via Ollama, L2-normalisering og cosine similarity via NumPy. Top-k 3 vælges pr. forespørgsel.
4. Lad den lokale LLM forudsige de samme test-inputs fra de hentede referencer. LLM får ikke regressionens parametre, kode, predictions eller testfacit; ingen tools. Valgfri baseline uden referencekontekst. Ét ekstra forsøg ved forkert numerisk format; ingen opdigtede estimater.
5. Først når predictions er gennemført, læses `test_targets_HiddenUntilEvaluation.csv` i `evaluation.py`. Beregn absolut fejl og MAE for begge metoder (og baseline, hvis valgt). Gem resultattabel, retrieval-log og graf.

Lineær regression er Supervised Learning og anvender Ordinary Least Squares (OLS) til Model Parameter Fitting: `y_hat = a*x + b`. OLS finder de parametre, der minimerer kvadrerede residualer, samme minimum som training MSE. Det er rigtig træning, men ikke et Gradient Descent-loop. RAG træner ikke LLM'ens vægte; den allerede trænede LLM får ny kontekst ved inference.

Training MSE måler gennemsnittet af kvadrerede fejl på træningsdata (DKK²). Test-MAE måler gennemsnittet af absolutte fejl på hold-out inputs (DKK). Det er test-MAE, som sammenligner metoderne. Semantiske embeddings garanterer ikke numerisk nærhed, og OLS bruger alle træningsobservationer, mens LLM får tre af fire chunks. Diskutér disse forskelle.

### Trænings- og testdata

| Træning: timer | Bruttoløn (DKK) |
|---:|---:|
| 5 | 1275 |
| 10 | 2510 |
| 15 | 3815 |
| 20 | 5050 |
| 25 | 6355 |
| 30 | 7580 |
| 35 | 8835 |
| 40 | 10140 |

Hold-out (syntetisk facit, ikke tilgængeligt under prediction): 8 timer / 2034 DKK, 18 timer / 4544 DKK og 32 timer / 8116 DKK. De små variationer sikrer, at forsøget ikke bare består af en perfekt multiplikationsopgave. Modellen er afgrænset til disse fiktive lønvilkår; tre testcases er ikke evidens for lønprognoser i virkeligheden.

### Outputfiler

| Fil under `ml/experiment/results/` | Indhold |
|---|---|
| `results.csv` | Input, faktisk target, regression-prediction, LLM-prediction og absolut fejl, evt. baseline. |
| `retrieval_log.json` | Modelindstillinger, systemprompt, hentede tekster, similarity scores, brugerprompts, rå svar, training metrics og MAE. |
| `regression_plot.png` | Træningsdata, regressionslinje og testfacit. |

Output regenereres ved ny kørsel. Gem kopi af en tidligere måling, hvis I vil sammenligne runs. Kontrollér `status: complete` i loggen; ved afbrudt/ugyldig kørsel bliver status `incomplete`, og der er ingen fuld sammenligning. Ret problemet og gentag. Brug ikke en hypotetisk LLM-værdi i synopsen.

Den rene OLS-del er kørt på det nye syntetiske datasæt: coefficient ca. 253,047619 DKK/time, intercept ca. 1,428571 DKK, training MSE ca. 343,452381 DKK² og test-MAE ca. 12,507937 DKK. Disse værdier er målt med scikit-learn, ikke LLM-resultater. Intercept er et matematisk estimat, ikke dokumentation for en faktisk grundløn.

Diskutér, hvad resultaterne viser, om referencekonteksten var nyttig, og hvornår specialiserede ML-modeller er bedre. Tre cases er tilstrækkelige til den lille øvelse, ikke til generelle statistiske konklusioner.

## 7. Dataforberedelse, begrænsninger og aflevering

De otte originale emnebaserede Markdown-noter fra den forenklede version er bevaret byte-for-byte. Gruppen har anvendt online AI til at samle og strukturere undervisningens PowerPoints. Online AI anvendes til dataforberedelse, ikke applikationens core answer generation under drift. Gem den faktisk anvendte konverteringsprompt, hvis tilgængelig. Kontrollér brugsrettigheder før deling. Noterne er ikke efterkontrolleret slide-for-slide, og AI kan have mistet eller fejlfortolket information.

Faglig refleksion: RAG garanterer ikke faktuel korrekthed. Datakvalitet, chunking, retrieval og modeladfærd påvirker svar. Grundlæggende prompt-injection-instruktioner reducerer ikke alle risici; kilder skal læses kritisk. Lokal drift reducerer ekstern dataoverførsel, men dataforberedelsen var online. RAG indebærer ikke modeltræning. Cosine similarity kan være mindre velegnet til numerisk nærhed end numeriske modeller.

Afgrænsning: ingen login, database, permanente samtaler, agenter, finetuning, egen Gradient Descent, separat ML-interface, automatiseret evaluering eller unit-testprojekt. Kravspecifikationen beskriver acceptkriterier. Aflever fungerende kildekode, prompts, konfiguration, dependencies, RAG-noter og målte resultater. Skriv separat synopsis på maksimalt 5 sider (README uden for grænsen): problem, målgruppe, scope, arkitektur, 4T, data, retrieval, ML, resultater, diskussion og begrænsninger.

## 8. Kontrolstatus og fejlfinding

Revisionen tager udgangspunkt i gruppens eksisterende .NET-repository og navngivningsprincipperne fra den seneste rene Python-version. C#-arkitektur, undervisningsnoter, 4T-systemprompt og modelindstillinger er bevaret. Python-modulerne er syntakskontrolleret, den rene regression er kørt på de nye syntetiske løndata, og forsøgets flow er kontrolleret med simulerede modelkald i en midlertidig mappe uden at gemme falske resultater i projektet. Ingen automatisk testpakke er tilføjet.

**Begrænsning:** Revisionsmiljøet havde ikke .NET SDK eller Ollama. Derfor er C#-projektet ikke kompileret eller kørt her, NuGet-restore er ikke verificeret, og hverken UI, RAG-kvalitet eller faktiske LLM-estimater er end-to-end-verificeret. Start med `dotnet restore` og `dotnet build` hos jer. Gennemfør derefter afsnit 4 og det fulde ML-eksperiment. Det er nødvendigt før aflevering.

| Problem | Løsning |
|---|---|
| `dotnet` findes ikke / NETSDK1045 | Installér .NET 10 SDK; kontrollér `dotnet --list-sdks`. |
| NuGet restore fejler | Kontrollér internet og adgang til nuget.org; kør restore igen. |
| Webadressen åbner ikke | Læs `Now listening on` i terminalen. Kontrollér port 5080. |
| Ollama kan ikke kontaktes | Start tjenesten, kontrollér `ollama list` og port 11434. |
| Model mangler | Kør `ollama pull` med det præcise konfigurerede lokale tag. |
| `/api/embed` mangler | Opdatér Ollama. Projektet bruger det nyere batch-endpoint. |
| Ingen undervisningsnoter | Kontrollér repository-roden `knowledge/` og `Rag:KnowledgeDirectory`. |
| Ingen relevante kilder | Kontrollér emnevalg, formulering, threshold og indeks. Genindlæs ved behov. |
| Modellen svarede ikke i tide | Prøv mindre model, og brug samme model til sammenligningerne. |
| `No module named experiment` | Kør fra `ml/`, ikke repository-roden. |
| Python dependencies mangler | Brug Python-executable fra `ml/.venv` og installér requirements.txt. |
| Ugyldigt tal i ML | Se `retrieval_log.json` og gentag med den samme lokalt kørende model. |

Teknisk reference: [Blazor render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0), [Ollama API](https://docs.ollama.com/api), [Markdig](https://www.nuget.org/packages/Markdig/0.41.3), [HtmlSanitizer](https://www.nuget.org/packages/HtmlSanitizer/11.0.74).

# LLM Agents, Agentic LLMs og agent orchestration

## Kursets klassifikation: LLM Agent versus Agentic LLM

| Begreb | Styringsprincip |
|---|---|
| LLM Agent | LLM vælger, hvordan den bevæger sig mod et mål. Instructions og harness fastlægger operating environment. |
| Agentic LLM | Udvikleren skriver execution workflow: trin, stier, betingelser og validation. Kode styrer transitions mellem trin. |
| Agent orchestration | Koordinering på tværs af agenter og opgaver. |

Dette er **kursets egen taksonomi**; “agentic AI” bruges bredere i industrien. Afgørende for klassifikationen er user-/developer-managed workflow transitions, ikke navnet på frameworket. En defineret tool list, approval checks eller runtime limits er ikke i sig selv nok til at kvalificere en løsning som Agentic LLM.

### Samme opgave, forskellig kontrol

- LLM Agent: Objective = implementér REST API endpoint. Agent + LLM planlægger og vælger handlinger; tools inkluderer files, shell og tests. Agenten afgør, hvornår den undersøger filer, skriver kode, kører tests og stopper; instructions guider sekvensen.
- Agentic LLM: samme objective, men harness kræver Generate (LLM implementerer) → Test (harness eksekverer) → Validate (kode kontrollerer resultat) → Done (success). Ved fejlet validation: programmér X retries tilbage til Generate. Modellen kan træffe beslutninger inde i et trin; koden styrer overgangen mellem trin.

*Kilder: `Week_8_LLM_Agents_and_Agentic_LLMs_EK (1).pdf`, slide 2–6; `Agent_Orchestration_Lesson (1).pdf`, slide 3.*

## Hermes: agent harness og toolchain

| Lag | Ansvar |
|---|---|
| Model provider | Model endpoint, credentials, cloud eller local inference. |
| Hermes harness | Agent loop, sessions, tools og instructions. |
| External capabilities | Tools, skills, memory og MCP connections. |

Undervisningen fokuserer på konfiguration og observation af Hermes, ikke på at bygge et nyt framework. Dashboardet giver adgang til fire områder:

- Models and providers: model, endpoint, keys, routing.
- Behaviour and profiles: instructions og preferences.
- Tools, skills og MCP: hvilke capabilities kan kaldes?
- Memory and sessions: hvilke informationer bevares?

*Kilde: `Week_8_LLM_Agents_and_Agentic_LLMs_EK (1).pdf`, slide 7, 11–12.*

## Hermes installation og praktisk inspektion

Linux, macOS eller Windows WSL2 (kommando fra undervisningen):

```bash
curl -fsSL https://hermes-agent.nousresearch.com/install.sh | bash
```

Gennemgå installationsscriptet før kørsel. Gennemfør initial setup og vælg provider; åbn ny terminal, hvis `hermes` ikke findes.

Native Windows PowerShell, uden krav om WSL:

```powershell
iex (irm https://hermes-agent.nousresearch.com/install.ps1)
```

Installeren tilføjer Hermes til brugerens PATH; åbn et nyt PowerShell-vindue. WSL2-brugere kan alternativt anvende Linux-installationen.

Fælles trin:

```bash
hermes --version
hermes setup
hermes dashboard
```

Vælg model provider og konfigurér adgang i setup. Kontrollér med en simpel request, at modellen svarer, før dashboard startes. Hold API keys ude af repositories og delte screenshots.

Live walkthrough: åbn dashboard, undersøg provider (er Mistral konfigureret?), tool permissions, skills, memory og profiles. Diskutér hvad LLM styrer versus harness. Kør én kort opgave og observer tool usage.

Ressourcer angivet på slides: https://hermes-agent.nousresearch.com, https://github.com/NousResearch/hermes-agent, https://hermes-agent.nousresearch.com/docs/getting-started/installation/. Verificér installation, credentials og dashboardadgang.

*Kilde: `Week_8_LLM_Agents_and_Agentic_LLMs_EK (1).pdf`, slide 8–12, 15.*

## Øvelse: vælg LLM Agent eller Agentic LLM

Vælg tilgang og begrund, hvor workflow control skal ligge:

| Scenario | Opgave / krav |
|---|---|
| Exploratory debugging | Undersøg intermittent API failure; nødvendige trin er ukendte. |
| Release validation | Hver ændring skal følge build → test → security-check → approval. |
| Legacy refactoring | Forbedr maintainability; beslut hvilke filer der undersøges, og hvilke ændringer der foreslås. |
| Data migration | Håndhæv ordered stages, validation gates, retry limits og rollback ved fejl. |

Diskutér, hvilke scenarier favoriserer LLM-directed workflow eller predefined workflow enforced by harness. Kan begge løse samme opgave? Hvilken fleksibilitet, hvilke garantier og trade-offs opstår? Hvor er validation, retries og rollback nødvendige? Hvad skal brugeren levere, konfigurere eller styre?

*Kilde: `Week_8_LLM_Agents_and_Agentic_LLMs_EK (1).pdf`, slide 13–14.*

## Agent orchestration: ansvar, handoffs og coordination patterns

Orchestration tilføjer:

- Responsibilities: hvilken agent ejer hver opgave?
- Handoffs: hvilke informationer og hvilken evidence sendes over grænsen?
- Coordination: hvad skal være færdigt, før næste opgave kan starte?
- Completion: hvem accepterer resultatet og stopper workflowet?

| Pattern | Styring og trade-off |
|---|---|
| Sequential | Kendt rækkefølge og simple dependencies; ventetid er eksplicit. |
| Parallel | Uafhængige opgaver kører sammen; resultater skal merges. |
| Supervisor | Koordinator delegerer dynamisk; beslutninger skal inspiceres. |
| Review loop | Feedback driver revision; kræver eksplicit grænse. |

To agenter skal have en begrundelse: adskilte permissions gør ansvar konkret. Deling af en model sparer ressourcer, men kan bevare fælles blind spots. Ekstra handoffs koster tid og tokens.

*Kilde: `Agent_Orchestration_Lesson (1).pdf`, slide 4–7.*

## Specification-based development

Tilgangen er inspireret af Unified Process, BDD, DDD og Specification-Driven Development. Specifikationer lægges i repository:

| Mappe | Dokumenter |
|---|---|
| `docs/requirements` | User stories eller use cases, domain models, acceptance requirements. |
| `docs/architecture` | Systemstruktur og architectural decisions med UML, C4 eller andre egnede modeller. |
| `docs/design` | Detaljeret UML-design, fx classes og interactions. |

Giv agenten repository med sammenhæng mellem requirements, architecture og design. Implementér og review én feature ad gangen. Slides giver ikke definitioner af BDD, DDD, UML og C4.

*Kilde: `Agent_Orchestration_Lesson (1).pdf`, slide 8.*

## Bounded review loop: Coder, Reviewer og Orchestrator

- Coder ejer implementation: skriver kode og retter problemer rapporteret af reviewer.
- Reviewer/tester ejer tests og findings: kontrollerer kode, kører tests og giver feedback.
- Orchestrator beslutter, hvilken agent der kører næste gang, og hvornår processen stopper.

Workflow: Coder (implementation) → Reviewer/tester (review + tests) → acceptance gate. Ved pass afsluttes SUCCESS. Ved fejl og færre end tre feedback returns sendes feedback til coder. Ved fejl ved grænsen afsluttes FAILURE.

### Shared state og private context

| Felt/kontekst | Formål |
|---|---|
| `attempt` | Antal coding attempts, starter ved 1. |
| `feedback_returns` | Handoffs tilbage til coder, 0–3. |
| `feedback` | Seneste findings og faktiske test evidence. |
| `passed` / `status` | Styrer routing og registrerer endeligt outcome. |
| Private agent messages | Friske for hver invocation; gemmes i run trace. |

Tre returns er ikke det samme som tre coding attempts: en indledende attempt og derefter op til tre returns kan give fire attempts.

### Routing decision (kode fra slide)

```python
if state["passed"]:
    return "finish"
if state["feedback_returns"] < 3:
    return "feedback"
return "finish"
```

Feedback node inkrementerer tælleren før returnering til coder.

### Agent tools og permissions

| Coder | Reviewer/tester |
|---|---|
| Læs implementation og tests | Læs implementation og tests |
| Skriv `calculator.py` | Skriv `test_calculator.py` |
| Afslut efter save | Kør reelle tests, inspicér results |
| Modtag seneste feedback | Indsend approving/rejecting review |

### Acceptance: hvad tæller som success?

Alle følgende skal være opfyldt:

- Reviewer godkender aktuelle filer.
- Generated tests og fixed acceptance checks består.
- Fresh verification matcher den reviewede implementation.
- Ingen agent invocation error i attempt.

*Kilde: `Agent_Orchestration_Lesson (1).pdf`, slide 4, 7, 9–10, 13, 15–16.*

## Praktisk orchestration-øvelse: Python, LangGraph, LangChain og Ollama

### Python environment

Windows PowerShell:

```powershell
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements-lock.txt
```

Linux/macOS:

```bash
python3 -m venv .venv
.venv/bin/python -m pip install -r requirements-lock.txt
```

Brug venv-Python til de resterende kommandoer. Slides viser efterfølgende kommandoer med `python` som kort form.

### Model og tool-call smoke test

```bash
ollama pull qwen2.5-coder:1.5b
ollama list
python check_environment.py
```

Forventet tool call: `echo_number(number=7)` og derefter `PASS`. Smoke test kontrollerer connectivity og ét tool call, men dokumenterer ikke coding- eller review-quality.

### Kør workflow

```bash
python selftest.py
python main.py --demo --allow-local-execution
python main.py --allow-local-execution
```

Demo er scripted; næste workflow-run anvender lokal model. Begge eksekverer tests og registrerer graph transitions.

### Kør den genererede calculator

```bash
python runs/YOUR_RUN_ID/calculator.py
```

Eksempel: First number: 12; Operation (+, -, *, /): /; Second number: 4; Result: 3.0. Test derefter division med nul, unsupported operator og invalid input.

Materialet omtaler Python, LangGraph, LangChain og Ollama, men indeholder ikke de fulde projektfiler eller en særskilt gennemgang af frameworkernes API'er.

*Kilde: `Agent_Orchestration_Lesson (1).pdf`, slide 1, 11–14, 17.*

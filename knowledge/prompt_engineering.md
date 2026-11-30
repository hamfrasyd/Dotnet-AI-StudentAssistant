# Prompt engineering

## De fire T'er (4T's)

Prompt engineering i faget struktureres med **Traits, Task, Tone, Target**. Formålet er at styre modellens svar, så det er nyttigt og kontrolleret, både i en chat og ved modelkonfiguration i OpenWebUI.

| T | Betydning | Eksempler fra undervisningen |
|---|---|---|
| Traits | Hvordan modellen ønskes at “tænke” og opføre sig; roller og behaviors. | “you are a expert developer”; “You are confident and sassy.” |
| Task | Den konkrete opgave. Vær specifik. | Formulér en enkel opgave og præcisér den. |
| Tone | Sprogstil i svaret. | Klart, direkte, uden hype, formelt eller uformelt. |
| Target | Målgruppe og dens mål/attributter. | Børn på 8–10 år, verdensledere eller udviklere; lære noget, forstå en effekt eller forbedre noget. |

Kilderne bruger både entals- og flertalsformer (Trait/Traits, Task/Tasks, Target/Targets); de beskriver samme fire dimensioner.

*Kilder: `AI_Machine_Learning_week2_EK (1).pdf`, slide 3–10; `Week3 (2).pdf`, slide 34; `Local AI week 4 (1).pdf`, slide 7; `Week9.pdf`, slide 21.*

## Permanente instruktioner, memory og dokumenter

Traits og Tone kan konfigureres mere permanent. Slideeksemplet viser ChatGPT-menuen “Customize ChatGPT” med felter for tiltale, beskæftigelse, ønskede traits og yderligere oplysninger. Undersøg tilsvarende funktionalitet i fx Gemini og Deepseek samt andre måder at påvirke svar på: Memory og Feed Documents.

OpenWebUI anvender samme 4T-struktur ved konfiguration af model behavior. Eksemplet viser konfiguration af adfærd; det er ikke en gennemgang af modeltræning.

*Kilder: `AI_Machine_Learning_week2_EK (1).pdf`, slide 11–12; `Local AI week 4 (1).pdf`, slide 7.*

## Øvelser: promptvariation

1. Vælg en eller to tilgængelige LLMs, fx ChatGPT, Gemini eller Deepseek.
2. Formulér en simpel opgave og giv den direkte til modellen.
3. Prøv i en anden tråd at forbedre svaret med de fire T'er.
4. Undersøg permanente Traits og Tone i flere AI-værktøjer samt Memory og dokumenter.
5. Gentag om muligt øvelserne på lokal AI.

Promptvariation kan også bruges til at undersøge ambiguity og hallucination: variér tone, sprog og setting uden at ændre det grundlæggende spørgsmål, eller test et bevidst opdigtet emne. Formålet er at observere, sammenligne og reflektere over svarene, ikke ukritisk acceptere dem.

*Kilder: `AI_Machine_Learning_week2_EK (1).pdf`, slide 10–14; `Week1 (2).pdf`, slide 29–31; `Week3 (2).pdf`, slide 13–14.*

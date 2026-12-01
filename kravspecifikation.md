# Krav og acceptkriterier

Problem: kursusmateriale fordelt på slides gør det tidskrævende at finde og forstå stoffet. Målgruppe: studerende på LLM for Developers. Værdi: kursusspecifikke forklaringer med sporbare kilder. LLM genererer pædagogisk svar fra hentet kontekst; den er ikke trænet på noterne.

| ID | Krav (MVP) | Acceptkriterium / verificering |
|---|---|---|
| R01 | Brugbar webgrænseflade | Ét spørgsmål kan sendes og et svar vises i Blazor (C#). Lokal UI-test. |
| R02 | Lokal LLM | Ollama på 127.0.0.1 genererer svar; ingen online fallback. Lokal smoke test. |
| R03 | RAG | Markdown → chunks → embeddings → top-k cosine → kontekst → LLM. Manuel lokal test. |
| R04 | Fire T'er | Traits, Task, Tone og Target står i aktiv systemprompt. Kodeinspektion. |
| R05 | Grounding og no-answer | Supported/unsupported spørgsmål og citations; no-sources stopper chatkald. Manuel lokal test. |
| R06 | Demonstrér retrieval-effekt | Samme spørgsmål og model, med/uden kontekst. Gem rå outputs og vurder. |
| R07 | Sporbarhed | Fil, overskrift, chunk-ID, score og faktisk kontekst kan inspiceres. |
| R08 | Reproducerbarhed | README, .csproj, Python requirements.txt, prompts, indstillinger og vidensmateriale medfølger. Afprøv frisk installation. |
| R09 | Separat numerisk sammenligning | Separat Python-program med arbejdstimer som feature og bruttoløn i DKK som target. Regression trænes på træningsdata; LLM får kun referenceeksempler og samme test-inputs. |
| R10 | Ingen testleakage | Test-facit læses først efter alle predictions; LLM får ingen regressionsoutput eller tools. |
| R11 | Målte resultater | Faktisk værdi, begge predictions, AE/MAE og retrieval-log; forklar forskelle og RAG-effekt. Skal køres lokalt. |
| R12 | Synopsis | Maks. 5 sider: problem, scope, arkitektur, 4T, ML, retrieval, resultat og refleksion. Gruppen færdiggør efter lokale forsøg. |
| R13 | Valgfri faglig udvidelse | Emnefilter begrænser retrieval til valgt dokument; Alle emner som standard. |

Out of scope: login, agenter/orchestration, egen LLM-træning, finetuning, automatisk slidekonvertering, cloud, permanent historik, separat ML-UI. Gradient Descent er pensum og kan forklares som alternativ; ikke påkrævet, da opgaven eksplicit tillader scikit-learn.

## User stories

- Som studerende vil jeg stille et fagligt spørgsmål og få et klart svar fra undervisningsmaterialet.
- Som studerende vil jeg se kilderne, så jeg kan kontrollere påstandene.
- Som studerende vil jeg få besked ved manglende materiale, frem for opdigtet kursusviden.
- Som studerende vil jeg kunne afgrænse søgningen til ét emne, eller søge på tværs.
- Som udvikler vil jeg kunne køre det separate ML-forsøg med identiske hold-out inputs og gemme målte resultater.

## Godkendt arkitektur

Ét fysisk .NET 10-projekt (Blazor Interactive Server) med logiske ansvarsområder. Et separat Python-eksperiment anvender scikit-learn. De deler kun den lokale Ollama-server; ingen C#-til-Python-kald eller delt RAG-indeks. Alle oprindelige undervisningsnoter bevares. Det separate ML-eksperiment anvender syntetisk bruttoløn for nyuddannede softwareudviklere baseret på arbejdstimer og en antaget timeløn omkring 253 DKK (med små variationer). Ingen automatiseret evalueringsharness eller unit-testprojekt genintroduceres. Manuel demonstration og faktiske ML-målinger er fortsat nødvendige.

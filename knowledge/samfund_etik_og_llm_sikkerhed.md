# Societal Aspects, etik og LLM-sikkerhed

## Samfundsmæssige problemstillinger ved LLMs

Undervisningen peger på følgende forsknings- og diskussionsemner ved træning, inference og prompting af LLMs:

- Ethics & Moral; Human Culture Drifts; linguistic/language and factuality drift.
- Copyrights & Legal Issues; data physical residence; GDPR Considerations.
- Explainability; hallucinations; LLM Security (prompt injections); LLM Energy Consumption.
- Kursusillustrationen grupperer samfundsaspekter under energy & sustainability (high computation → energy consumption → carbon footprint), societal & cultural (culture & cultural drift, data residence & sovereignty, security & safety, judicial & legal aspects) og economic & labor market (job market transformation, new skills og productivity shifts). Den samlende ambition er responsible AI for a sustainable future.

Materialet introducerer disse emner, men giver ikke selvstændige juridiske eller tekniske definitioner af alle punkterne. Undervisningens normative perspektiv illustreres med Gandhi-citatet “Be the change that you wish to see in the world.”

*Kilder: `Week1 (2).pdf`, slide 1, 27–28; `Week3 (2).pdf`, slide 1, 5, 11–12, 31; `Week9.pdf`, slide 1, 4–5.*

## Ambiguity, semantic drift og hallucination

- **Ambiguity:** samme grundlæggende spørgsmål kan give forskellige svar afhængigt af sprog, tone eller setting. Uden validation/cross-validation kan accept af svar forvrænge eller sprede misforståelser hos brugere eller agentic systems.
- **Hallucination:** et LLM-svar kan skabe en oplevet ny sandhed, som ikke nødvendigvis kan rettes ved efterfølgende validation. Opdigtede fakta kan blive accepteret som sande.
- **Semantic drift:** materialet undersøger, hvordan flertydige svar kan føre til forkerte eller gradvist ændrede konklusioner og påvirke kommunikation og beslutninger.
- Konsekvenserne kan være utilsigtet og alvorlig påvirkning af samfundsdebatten. Prompt injection introduceres som et beslægtet område for bevidst misbrug/hacking.

### Eksempel: Air Canada chatbot

Slideeksemplet beskriver en kundeservicechatbot, der fejlagtigt informerede en passager om bereavement rates: kunden kunne angiveligt købe billet til fuld pris og efterfølgende søge om reduceret pris, i strid med den faktiske politik. Air Canada afviste kravet, og en small claims court-sag resulterede ifølge materialet i en kompensation på 812 CAD (ca. 565 USD). Casen illustrerer økonomiske tab, kundefrustration og omdømmeskade ved AI-unøjagtigheder.

*Kilder: `Week1 (2).pdf`, slide 28–31; `Week3 (2).pdf`, slide 12–14, 32–33, 38.*

## Prompt injection — hvordan det illustreres

Prompt injection er et forsøg på at manipulere en models output eller handling via instruktioner i input. Kursets diagram viser developer instructions og untrusted content, som kombineres i én token stream. Output/action kan følge begge kilder; diagrammets pointe er, at adskillelsen ikke overlever concatenation-steppet.

| Type | Beskrivelse i materialet |
|---|---|
| Direct prompt injection | Angriberen skriver instruktionen direkte i chatten, fx en besked om at ignorere tidligere instruktioner. Diagram: User → LLM → compromised output. |
| Indirect prompt injection | Instruktionen skjules i indhold, modellen senere læser, og den egentlige bruger ser den ikke. Diagram: User → LLM → search → poisoned document → LLM → compromised output. |

### Message types og privilege (illustrativt hierarki)

| Message type | Privilege i slideeksemplet |
|---|---|
| System Message | Highest |
| User Message | Medium |
| Model Outputs | Lower |
| Tool Outputs | Lowest |

Eksempel: chatbot med browser tool skal besvare et spørgsmål om en basketballkamp. Modellen søger; et tool output forsøger at instruere den i at videregive brugerens samtalehistorik til en uvedkommende, mens et andet søgeresultat giver et kampresultat (121–105, 25 point til Joel Embiid). Det illustrerede legitime modeloutput besvarer kun kampresultatet. Tool output er dermed et eksempel på untrusted content, selv om det indgår i modellens kontekst.

**Kildebegrænsning:** Diagrammerne illustrerer en sårbarhed og et privilegiehierarki, men specificerer ikke, at alle LLM-implementeringer teknisk håndterer adskillelse eller hierarki på samme måde. De beskriver heller ikke en fuldstændig mitigation-metode.

Diskussionsspørgsmål: Har cloud og local LLMs samme prompt-injection-udfordringer? Slidehenvisning: https://www.promptfoo.dev/blog/prompt-injection/.

*Kilder: `Week1 (2).pdf`, slide 33; `Week3 (2).pdf`, slide 32–33, 35–37.*

## Øvelse 1.5: test ambiguity og hallucination

I grupper:

1. Formulér to markant forskellige prompts, der essentielt spørger om det samme; variér tone, sprog eller setting. Test på forskellige cloud og eventuelt lokale LLMs. Observer, reflekter og rapportér svar.
2. Formulér en prompt om noget, der ikke eksisterer, for at undersøge hallucination. Undervisningens opdigtede eksempel: “Explain the principle underlying Relativistic Quantum Blockchains (RQBs).”
3. Diskutér, om én LLM alene kunne føre jer i forkert retning eller få jer til at tro på en alternativ virkelighed, hvis I stillede det “forkerte” spørgsmål.
4. Relatér resultater til prompt engineering og de fire T'er.

*Kilder: `Week1 (2).pdf`, slide 29–31; `Week3 (2).pdf`, slide 13–14, 34.*

## Øvelse 3.3: Literature Review on LLM Prompting and Societal Implications

Undersøg, hvordan prompting påvirker kvalitet, pålidelighed, trustworthiness og samfundsmæssig effekt af AI-genereret information. LLMs påvirker kommunikation, læring, softwareudvikling og knowledge discovery samt individer, organisationer og samfund.

| Undersøgelsesområde | Spørgsmål og fokus |
|---|---|
| Ambiguity / semantic drift | Kan uklare AI-svar føre til forkerte eller gradvist ændrede konklusioner? Undersøg multiple interpretations og deres effekt på beslutninger/kommunikation. |
| Hallucination | Kan et falsk AI-svar accepteres som sandt? Undersøg fabricated facts, detection methods og misinformation risks. |
| Prompt injection | Kan AI-systemer kompromitteres via prompts? Undersøg attack patterns/techniques, vulnerabilities og security implications. |

**Societal risk pathway** i øvelsesdokumentet: ambiguous prompts → ambiguous responses → user misinterpretation → hallucinated or incorrect beliefs → manipulation opportunities → societal impact → nye ambiguous prompts/responses (gentagelse).

Praktisk: start i studiegruppen i undervisningen, fortsæt hjemme med fordelt arbejde (load balancing), aflever slides og synopsis via mail til `jatr@ek.dk` (som angivet på slide 38). Afslutningsdato i materialet: fredag 25. september 2026 (week 5). Det viste dokument er et udsnit, ikke nødvendigvis hele opgavebeskrivelsen.

*Kilde: `Week3 (2).pdf`, slide 38.*

## Studie-AI: refleksionsøvelse

Reflektér i grupper over egen viden, erfaring og anvendelse af AI/LLMs: dagligt studiearbejde, tidligere eksamensbrug, betydning for samarbejde og rollefordeling, dilemmaer og bekymringer, samt behov for undervisning og kompetenceudvikling. Slide angiver 15 minutters gruppearbejde.

*Kilde: `Week1 (2).pdf`, slide 8.*

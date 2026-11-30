# Embeddings og sprogmodeller

## LLM-arkitektur og next-token prediction

Kursusforsiden viser en Transformer Decoder med multiple layers. Den illustrerede sekvens er:

1. Input (prompt), fx “The future of AI is”.
2. Token + Position Embedding.
3. Masked Multi-Head Attention → Add & Norm.
4. Feed Forward → Add & Norm. Grafikken viser også skip-forbindelser omkring attention og feed forward.
5. Transformer Decoder (multiple layers) → output (next token), fx “transformative”.

Pre-training beskrives med massive data, self-supervised learning og next token prediction. Mulige capabilities: reasoning, generation, translation, summarization og code. Det er en oversigtsgrafik; den giver ikke yderligere matematiske definitioner af attention eller transformerens lag.

*Kilder: `Week1 (2).pdf`, slide 1; `Week3 (2).pdf`, slide 1; `Week9.pdf`, slide 1.*

## Embedding maps og dokumentlighed

Nomic bruges som eksempel på et embedding map: en visualisering af mange tekster som punkter i et rum, med farvede områder/grupper. Undervisningen forbinder embeddings med træning ved minimering af en loss function. Den konkrete Nomic-metode søger at skelne de mest lignende dokumenter fra irrelevante dokumenter.

I local RAG anvendes embeddings af dokumentchunks og af brugerens spørgsmål, så relevante chunks kan findes ved retrieval før svaret genereres.

*Kilder: `Week1 (2).pdf`, slide 26; `Week3 (2).pdf`, slide 10, 27; `Week9.pdf`, slide 10; `local_rag (1).pdf`, slide 1, 4, 7.*

## Unsupervised Contrastive Pretraining (Nomic)

Det indlejrede uddrag af Nomic Embed Text Technical Report, afsnit 4.3, beskriver unsupervised contrastive pretraining med **InfoNCE contrastive loss** (van den Oord et al., 2019). For en batch $B=((q_0,d_0),(q_1,d_1),\ldots,(q_n,d_n))$ minimeres følgende loss:

$$\mathcal L_C=-\frac{1}{n}\sum_i\log\frac{e^{s(q_i,d_i)/\tau}}{e^{s(q_i,d_i)/\tau}+\sum_{j\ne i}^{n}e^{s(q_i,d_j)/\tau}}$$

- $s(q,d)$ er cosine similarity mellem $q$ og $d$.
- Kilden anvender vægtene fra `nomic-bert-2048` som initialisering.
- Batch size 16.384 giver mange in-batch negatives.
- Encoder architecture og training strategy er optimeret for at kunne opnå denne batch size.
- AdamW med learning rate $2\cdot10^{-5}$, $\beta_1=0.9$, $\beta_2=0.999$. Weight decay nævnes, men værdien er skjult/ikke sikkert læsbar i uddraget.
- $\tau$ er anvendt i formlen, men ikke defineret i det viste udsnit. Summationsnotationen følger udsnittet; batchens indeksering og normalisering er ikke yderligere forklaret.

### Ressourcer fra slides

- https://atlas.nomic.ai/map/nomic-text-embed-v1-5m-sample
- https://static.nomic.ai/reports/2024_Nomic_Embed_Text_Technical_Report.pdf

*Kilder: `Week1 (2).pdf`, slide 26; `Week3 (2).pdf`, slide 10, 27; `Week9.pdf`, slide 10.*

## Text Corpora and Embeddings — øvelse 3.2

Frivillig forberedelse til language modeling:

1. Hent `corpus.txt` og `train_embeddings.ipynb` fra ItsLearning.
2. Kør notebooken i VS Code eller Anaconda Navigator → Jupyter Notebooks.
3. Læs især afsnit 4 og 5 og forstå trinene.
4. Ændr parametre, især `LEARNING_RATE`. Prøv at bryde fitting med ændringer mellem 0,0 og 1,0.

Illustrationen viser et tredimensionalt embedding space (PC 1, PC 2, PC 3) ved step 0 og et training-loss-plot med training step på x-aksen; den sammenholder alle aktive par, trackede ord og en utrænet baseline. Selve notebooken og dens træningskode er ikke vedhæftet.

Word-2-vec, clustering, pre-training set og training angives som emner på vej mod LLMs. De gennemgås ikke detaljeret i de tilgængelige slides. Video nævnt på slide: https://www.youtube.com/watch?v=LPZh9BOjkQs.

*Kilder: `Week1 (2).pdf`, slide 25; `Week3 (2).pdf`, slide 28–29.*

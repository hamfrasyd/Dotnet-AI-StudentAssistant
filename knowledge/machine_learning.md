# Machine Learning (ML)

## AI, Machine Learning og Large Language Models

- **Artificial Intelligence (AI):** det brede felt, hvor maskiner kan opfatte, ræsonnere og handle. Omfatter bl.a. rule-based systems, search/optimization, planning, expert systems, robotics, NLP og computer vision.
- **Machine Learning (ML):** delmængde af AI, hvor systemer lærer mønstre fra data for at foretage forudsigelser eller beslutninger. Eksempler: supervised learning, unsupervised learning og reinforcement learning.
- **Large Language Models (LLMs):** delmængde af ML, som anvender deep learning til at lære sprog og generere menneskelignende tekst. Trænes på store tekstmængder. Eksempler: GPT, Claude, Llama og PaLM.
- Mængdeforholdet er LLM ⊂ ML ⊂ AI. Ikke alle AI-systemer er ML, og ikke alle ML-modeller er LLMs.
- LLMs kan have milliarder af parametre og ikke-lineære funktioner.

*Kilder: `Week1 (2).pdf`, slide 10; `Week3 (2).pdf`, slide 7–8; `Week9.pdf`, slide 7–8.*

## Generelt træningsprincip og neural-network-illustration

Kursusforsidens grafik viser en model med parametre $\theta$, input $x$ og output $y$, samt en generel minimering af gennemsnitlig loss:

$$y=f(x;\theta)$$

$$\min_{\theta}\frac{1}{n}\sum_{i=1}^{n}\mathcal L(y_i,\hat y_i)$$

Grafikken viser et netværk af forbundne noder, Gradient Descent på en loss-overflade, et fit til datapunkter og en faldende training loss over epochs. Dens illustrative Python-lignende træningsloop er:

```python
for epoch in range(E):
    for X_batch, y_batch in loader:
        y_pred = model(X_batch)
        loss = loss_fn(y_pred, y_batch)
        loss.backward()
        optimizer.step()
        optimizer.zero_grad()
```

Det er en illustration, ikke et komplet program med imports, data og initialisering.

*Kilder: `Week1 (2).pdf`, slide 1; `Week3 (2).pdf`, slide 1; `Week9.pdf`, slide 1.*

## Data Science Taxonomy

| Analyseniveau | Spørgsmål |
|---|---|
| Descriptive | Hvad er der sket? |
| Diagnostic | Hvordan skete det? |
| Predictive | Hvad kommer til at ske? |
| Prescriptive | Hvordan kan forudsigelsen anvendes? |

Diagrammet viser en progression fra descriptive til prescriptive. ML fremhæves omkring predictive og prescriptive; LLM placeres inden for ML.

*Kilder: `Week1 (2).pdf`, slide 11; `Week3 (2).pdf`, slide 7; `Week9.pdf`, slide 7.*

## Machine Learning som cyklisk proces

1. Business Case — fastlæg forretningsproblemet.
2. Data Acquisition — indsamling af data.
3. Feature Engineering.
4. Develop Model.
5. Train Model — minimér cost/error/loss function.
6. Validate Model — kontrollér den trænede model på et testdatasæt.
7. Deploy Model.

Processen er cyklisk. En valideret model anvendes til at forudsige output fra nye data. Undervisningen understreger princippet med George Box' formulering: “All models are wrong, but some are useful”.

*Kilder: `Week1 (2).pdf`, slide 9, 12, 23; `Week3 (2).pdf`, slide 5, 7, 9, 16; `Week9.pdf`, slide 4, 6–7, 9.*

## ML-landskab og valg af algoritme

Undervisningens beslutningsdiagram (Machine Learning Landscape) opdeler ML-opgaver i classification, regression, clustering og dimensionality reduction. Diagrammets tærskler og anbefalinger er gengivet som illustration, ikke som universelle regler.

- Start: flere end 50 samples? Hvis nej, skaf flere data.
- **Classification:** forudsig en kategori med labeled data. Ved under 100.000 samples: Linear SVC; hvis det ikke virker, undersøg om det er text data (ja: Naive Bayes; nej: KNeighbors Classifier, alternativt SVC/Ensemble Classifiers). Ved mindst 100.000: SGD Classifier, eventuelt kernel approximation.
- **Regression:** forudsig en mængde (quantity). Ved under 100.000 samples: vurder om få features er vigtige. Ja: Lasso/ElasticNet. Nej: RidgeRegression/SVR(kernel='linear'), alternativt SVR(kernel='rbf')/EnsembleRegressors. Ved mindst 100.000: SGD Regressor.
- **Clustering:** kategorier uden labeled data. Hvis antal kategorier kendes: under 10.000 samples → KMeans (alternativer: Spectral Clustering/GMM); ellers MiniBatch KMeans. Hvis antal kategorier ikke kendes: under 10.000 → MeanShift/VBGMM; ellers angives “tough luck”.
- **Dimensionality reduction:** hvis formålet er at undersøge data (“just looking”), start med Randomized PCA. Hvis den ikke virker: under 10.000 samples → Isomap/Spectral Embedding, alternativt LLE; ellers kernel approximation. Ved “predicting structure” giver diagrammet ikke en metode (fører til “tough luck”).

*Kilder: `Week1 (2).pdf`, slide 13; `Week3 (2).pdf`, slide 7; `Week9.pdf`, slide 7.*

## Model som funktion og lineær regression

En ML-model er en funktion, der omdanner input $x$ til output $f(x)$. Eksempel: $x=[1,2,3,4]$, $f(x)=[1,4,9,16]$.

Den simple lineære predictive model er:

$$f(x)=a\cdot x+b$$

Også skrevet $y=ax+b$. To parametre: $a$ (slope/coefficient) og $b$ (bias/intercept). Begge kan antage uendeligt mange værdier; målet er at finde det parameterpar, der passer bedst til data. Diagrammet viser vandrette linjer for $a=0$, $b\ne0$, skrå linjer for $a\ne0$, $b\ne0$ samt lodrette linjer betegnet $a=\text{Inf}$, $b\ne0$. Sidstnævnte er illustrativ ekstremnotation i kilden, ikke en angivet gyldig endelig parameter.

Underviseren anfører, at **Model Parameter Fitting** kunne være en mere præcis betegnelse end “training”, fordi sidstnævnte kan give indtryk af, at modellen er levende eller bevidst.

*Kilder: `Week1 (2).pdf`, slide 14–16, 18; `Week3 (2).pdf`, slide 8, 17–20; `Week9.pdf`, slide 2, 8, 12–15.*

## Loss function og Gradient Descent

For $N$ datapunkter $(x_i,y_i)$, $i\in\{1,\ldots,N\}$, har den lineære model $f(x)=ax+b$ følgende loss function (gennemsnitlig kvadreret fejl, MSE):

$$L(a,b)=\frac{1}{N}\sum_{i=1}^{N}(a\cdot x_i+b-y_i)^2$$

Målet er at minimere $L$ ved at tilpasse $a$ og $b$.

### Gradient Descent — fremgangsmåde

1. Loss-funktionen er parabolsk i de to parametre $a$ og $b$.
2. Foretag et initialt gæt på $a$ og $b$.
3. Find retningen for stejleste nedstigning (største hældning nedad).
4. Bevæg parametrene trinvist ned ad loss-overfladen.
5. Fortsæt indtil convergence.

Diagrammet viser en skålformet loss-overflade med baner fra startpunkter til minimum. I undervisningens håndøvelse illustreres én iteration som høj tolerance, høj fejl og lav accuracy; Python-eksemplet med 10+ iterationer illustrerer lavere tolerance og fejl samt højere accuracy. Dette er kildens konkrete sammenligning, ikke et generelt løfte om, at flere iterationer altid forbedrer validering.

`LEARNING_RATE` er den parameter, man eksperimenterer med i notebook-øvelsen; prøv værdier mellem 0,0 og 1,0 og se, om fitting kan brydes. Kilden viser plots af aktuelle fits og training/validation loss mod iteration, men angiver ikke den generelle parameteropdateringsformel.

*Kilder: `Week3 (2).pdf`, slide 17–23; `Week9.pdf`, slide 12–17.*

## K-fold cross-validation

I øvelsen gentages fitting på K batches af training data og validation data. Materialet beskriver udvælgelsen som tilfældig og giver K estimater for slope og bias. Week 9 anvender K = 5, altså fem fits. Diagrammet viser to parallelle fits pr. fold med forskellige initialiseringer samt gennemsnitlig loss på tværs af folds (log scale).

**Kildebegrænsning:** Materialet specificerer ikke, hvordan foldene konstrueres, eller om de er disjunkte. Beskrivelsen er gengivet uden at supplere med en ekstern definition.

*Kilder: `Week3 (2).pdf`, slide 24; `Week9.pdf`, slide 18.*

## Højdimensionel optimering, lokale og globale minima

- Med tre parametre søges minimum i et volumen frem for på en overflade. Eksempelillustrationen bruger $f(x,y)=a x+b y+c$ og viser en gradient descent-bane mod minimum.
- I meget høj dimension (fx 700 milliarder parametre i undervisningens eksempel) med ikke-lineære funktioner kan der være mange lokale minima. Det er ikke sikkert, at træningen finder det globale minimum; den kan ende i en lokal dal (local trough).
- Kilden bruger dette til at perspektivere, at sprogmodeller ikke har én matematisk, semantisk eller syntaktisk sandhed; træning kan vare måneder. Week 9 omtaler lokale løsninger metaforisk som, at LLMs taler dialekt.
- Week 9, slide 2, viser desuden et 3D-landskab og et håndtegnet lineært fit. Den synlige del af 3D-funktionen er $f(x,y,z)=(x^2-1)^2+(y^2-1)^2+(z^2-1)^2+a_x x+a_y y+a_z z+\ldots$. Den resterende formel og dele af de håndskrevne beregninger er afskåret eller uklare; derfor er de ikke rekonstrueret.
- **Kildeuklarhed:** titlen “Multiple local minima – Global maximum” siger maximum, mens brødteksten og optimeringsmålet omtaler global minimum.

*Kilder: `Week3 (2).pdf`, slide 25–26; `Week9.pdf`, slide 2, 19.*

## Overfitting og outliers

- **Overfitting:** modellen bliver for følsom og kan dermed være forkert, selv om fejlen på træningsdata er lille. Diagrammet sammenligner en førstegradslinje med acceptabel fejl og en mere kompleks ottendegradskurve med mindre fejl, men store udsving.
- Kilden nævner hallucinations i forbindelse med overfitting, men giver ikke en mekanisme, der ligestiller dem.
- **Outliers:** afvigende datapunkter kan føre til en misvisende vurdering af, at en model passer godt. Illustrationen viser en gruppe punkter væk fra den øvrige lineære trend.
- Undersøg, om modellen er forkert, om data er forkerte, om flere dimensioner er nødvendige, eller om problemet er af en anden type.

*Kilde: `Week1 (2).pdf`, slide 17, 21.*

## Praktiske øvelser i lineær regression og Gradient Descent

- **1.1:** fit en ekstremt simpel ML-model i hånden på datapunkter i koordinatsystemet.
- **1.2:** gentag med MS Excel, Google Sheets, LibreOffice eller tilsvarende.
- **1.3:** automatisér lineær regression i Python med Jupyter Notebook, Visual Studio Code eller Spyder. Brug Kaggle salary data fra ItsLearning (week 1 resources). Diagrammet viser Salary som funktion af Years of Experience.
- **1.4:** gentag de samme ML-trin i en chatbot, fx Mistral, Qwen, Ollama, ChatGPT, Claude eller Gemini.
- **ML Demo 1:** fra pen og papir/1D til Anaconda og Iris-datasættet; illustration af mere spredte datapunkter.
- **Åben øvelse:** hent eget Kaggle-datasæt, brug tilhørende notebook, skriv en selv eller find en generisk SciKit Learn-notebook. Fokusér på validation med testdata. Vurdér resultater, meningsfuld lineær afhængighed og om en anden kurve passer bedre.
- **3.1:** brug Scikit Learn diabetes data og `gradient_descent_linear_regression.ipynb` fra ItsLearning. Kør i VS Code eller Anaconda Navigator → Jupyter Notebooks. Læs især afsnit 4 og 5; ændr `LEARNING_RATE` mellem 0,0 og 1,0 og prøv at bryde fitting. Plottet bruger standardiseret BMI-feature som input og sygdomsprogression som target.

### Kodeeksempel: coefficient og intercept

Fra skærmbilledet i øvelse 1.3/1.4 (udsnit, ikke et komplet program):

```python
# Regressor coefficients and intercept
print(f'Coefficient: {regressor.coef_}')
print(f'Intercept: {regressor.intercept_}')
```

Det viste eksempel har coefficient ca. 9312,575 og intercept ca. 26780,099. Kilden viser ikke resten af notebookens kode i læsbar form.

*Kilde: `Week1 (2).pdf`, slide 19–20, 34.*

### Ressourcer nævnt på slides

- https://www.kaggle.com/datasets?search=linear+regression
- https://scikit-learn.org/stable/datasets/toy_dataset.html#diabetes-dataset

*Kilder: `Week1 (2).pdf`, slide 16, 18–22, 34; `Week3 (2).pdf`, slide 17, 22–24; `Week9.pdf`, slide 2, 12, 17–18.*

## Videre emner

Undervisningen nævner optimization, Word-2-vec, clustering, pre-training set og training som retning mod sprogmodeller. Neural networks og spørgsmålet om, hvorfor de lærer effektivt, nævnes som muligt senere emne. Week 9 viser en neural-network-graf for tegnklassifikation: input med tre tegn (28 × 84 pixels) → Conv 1 (kernels + 4 maps) → Conv 2 (8 maps) → tre softmax heads → inferred tegn og loss (mean −log p(true)). Ved step 0 angives loss/letter 2.303, letter accuracy 10 % og triple accuracy 0 %. Grafen viser et konkret eksempel med loss 2.52 og et forkert inferred output. Der gives ikke en egentlig gennemgang af netværkets algoritme.

*Kilder: `Week1 (2).pdf`, slide 24–25; `Week3 (2).pdf`, slide 28–29; `Week9.pdf`, slide 23.*

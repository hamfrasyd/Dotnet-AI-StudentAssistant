"""Separat ML-eksperiment: lineær regression vs. lokal LLM + RAG.

Kør fra ml/: python -m experiment.run_experiment [--baseline]
Modellerne har identiske test-inputs; testfacit læses først efter predictions.
"""

import argparse
import json
from typing import Any

from .config import CHAT_MODEL, EMBEDDING_MODEL, CONTEXT_WINDOW, TEMPERATURE, REFERENCE_TOP_K, RESULTS_DIRECTORY
from .dataset import read_csv, load_test_inputs
from .linear_regression import train_regression_model, calculate_training_metrics, predict_salaries
from .ollama_client import OllamaError, OllamaClient
from .reference_rag import SYSTEM_PROMPT, VectorStore, build_context, predict_salary_with_llm
from .evaluation import evaluate_predictions, write_results, plot_regression_model


def run_experiment(include_baseline: bool = False) -> None:
    """Koordinér de fem ML-processer uden at blande metoderne sammen."""
    RESULTS_DIRECTORY.mkdir(parents=True, exist_ok=True)
    log_path = RESULTS_DIRECTORY / "retrieval_log.json"

    # Fjern gamle resultater, så de ikke ligner resultater fra denne kørsel.
    for file_name in ("results.csv", "regression_plot.png"):
        (RESULTS_DIRECTORY / file_name).unlink(missing_ok=True)

    retrieval_log: dict[str, Any] = {
        "model": CHAT_MODEL,
        "embedding_model": EMBEDDING_MODEL,
        "temperature": TEMPERATURE,
        "context_window": CONTEXT_WINDOW,
        "top_k": REFERENCE_TOP_K,
        "system_prompt": SYSTEM_PROMPT,
        "include_baseline": include_baseline,
        "cases": [],
        "status": "incomplete",
    }

    def save_log() -> None:
        log_text = json.dumps(retrieval_log, ensure_ascii=False, indent=2, allow_nan=False)
        log_path.write_text(log_text, encoding="utf-8")

    save_log()

    try:
        # 1. Data: indlæs kendte træningsdata og hold-out inputs, men IKKE facit.
        training_rows = read_csv("training_data_KnownObservations.csv")
        test_inputs = load_test_inputs(training_rows)

        # 2. Traditionel ML: fit → lærte parametre → predictions på nye timetal.
        regression_model = train_regression_model(training_rows)
        training_metrics = calculate_training_metrics(regression_model, training_rows)
        regression_predictions = predict_salaries(regression_model, test_inputs)

        retrieval_log["training"] = training_metrics
        save_log()
        print(f"Model: y = {training_metrics['coefficient']:.6f} * x + {training_metrics['intercept']:.6f}")
        print(f"Training MSE: {training_metrics['training_mse']:.6f} DKK²")

        # 3. Ingestion: kun training_data_KnownObservations.csv bruges i forsøgets egen vector store.
        ollama_client = OllamaClient()
        ollama_client.validate_installed_models()
        reference_vector_store = VectorStore(training_rows, ollama_client)

        # 4. LLM forudsiger samme inputs uden regressionens resultater eller testfacit.
        prediction_records: list[dict[str, Any]] = []

        for hours_worked, regression_prediction in zip(test_inputs, regression_predictions):
            retrieved_chunks = reference_vector_store.retrieve_chunks(hours_worked)
            reference_context = build_context(retrieved_chunks)
            rag_result = predict_salary_with_llm(ollama_client, hours_worked, reference_context)

            case = {
                "hours_worked": hours_worked,
                "retrieved": [
                    {
                        "chunk_id": retrieved_chunk.chunk.chunk_id,
                        "text": retrieved_chunk.chunk.text,
                        "cosine_similarity": retrieved_chunk.similarity,
                    }
                    for retrieved_chunk in retrieved_chunks
                ],
                "rag": rag_result,
            }
            record = {
                "hours_worked": hours_worked,
                "regression_prediction": regression_prediction,
                "llm_rag_prediction": rag_result["prediction"],
            }

            retrieval_log["cases"].append(case)
            save_log()

            if include_baseline:
                # Samme systemprompt og testinput, men tomt referencefelt.
                baseline_result = predict_salary_with_llm(ollama_client, hours_worked, "")
                case["baseline"] = baseline_result
                record["llm_baseline_prediction"] = baseline_result["prediction"]
                save_log()

            prediction_records.append(record)
            print(f"{hours_worked:g} timer: regression {regression_prediction:.2f} DKK; LLM + RAG {rag_result['prediction']} DKK")

        # 5. Evaluering: testfacit læses først efter alle predictions.
        mean_absolute_errors = evaluate_predictions(prediction_records, test_inputs, include_baseline)
        write_results(prediction_records, mean_absolute_errors, RESULTS_DIRECTORY / "results.csv")
        plot_regression_model(regression_model, training_rows, prediction_records, RESULTS_DIRECTORY / "regression_plot.png")

        retrieval_log["mae_dkk"] = mean_absolute_errors
        retrieval_log["status"] = "complete"
        save_log()

        for record in prediction_records:
            print(record)

        for method, mae in mean_absolute_errors.items():
            print(f"{method}: MAE = {mae:.4f} DKK")

        print(f"Se results.csv, retrieval_log.json og regression_plot.png i {RESULTS_DIRECTORY}.")
    except (OllamaError, ValueError, OSError, KeyError) as error:
        retrieval_log["status"] = "incomplete"
        retrieval_log["error"] = str(error)
        save_log()
        raise


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--baseline", action="store_true", help="Også LLM uden RAG (valgfrit)")
    args = parser.parse_args()

    try:
        run_experiment(args.baseline)
    except (OllamaError, ValueError, OSError, KeyError) as error:
        parser.exit(1, f"Forsøget kunne ikke fuldføres: {error}\n")


if __name__ == "__main__":
    main()

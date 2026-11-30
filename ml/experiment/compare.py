"""Obligatorisk, separat eksperiment: OLS vs. lokal LLM + RAG.

Kør fra ml/: python -m experiment.compare [--baseline]
Denne fil koordinerer forsøgets fem trin. Selve ML- og RAG-logikken er i egne moduler.
"""
import argparse
import json
from .config import (CHAT_MODEL, EMBEDDING_MODEL, CONTEXT_WINDOW, TEMPERATURE,
                     REFERENCE_TOP_K, RESULTS_DIRECTORY)
from .dataset import read_csv, load_test_inputs
from .linear_regression import train_regression, training_summary, predict_costs
from .ollama_client import ModelError, OllamaClient
from .reference_rag import SYSTEM_PROMPT, ReferenceIndex, format_context, predict_with_llm
from .evaluation import evaluate_predictions, save_results, plot_regression


def run(include_baseline: bool = False) -> None:
    """Træn, forudsig, hent referencer, forudsig med LLM, evaluér på hold-out."""
    RESULTS_DIRECTORY.mkdir(parents=True, exist_ok=True)
    log_path = RESULTS_DIRECTORY / "retrieval_log.json"
    # Fjern gamle resultater, så de ikke fremstår som resultater af en ny ufuldstændig kørsel.
    for filename in ("results.csv", "regression_plot.png"):
        (RESULTS_DIRECTORY / filename).unlink(missing_ok=True)
    retrieval_log = {
        "model": CHAT_MODEL, "embedding_model": EMBEDDING_MODEL, "temperature": TEMPERATURE,
        "context_window": CONTEXT_WINDOW, "top_k": REFERENCE_TOP_K, "system_prompt": SYSTEM_PROMPT,
        "include_baseline": include_baseline, "cases": [], "status": "incomplete",
    }

    def save_log() -> None:
        log_path.write_text(json.dumps(retrieval_log, ensure_ascii=False, indent=2, allow_nan=False), encoding="utf-8")

    save_log()
    try:
        # 1. Indlæs træningsdata og ukendte input (ikke testfacit).
        training_rows = read_csv("training.csv")
        test_inputs = load_test_inputs(training_rows)

        # 2. Traditionel supervised ML: tilpas parametrene og beregn predictions.
        regression_model = train_regression(training_rows)
        summary = training_summary(regression_model, training_rows)
        regression_predictions = predict_costs(regression_model, test_inputs)
        retrieval_log["training"] = summary
        save_log()
        print(f"Model: y = {summary['coefficient']:.6f} * x + {summary['intercept']:.6f}")
        print(f"Training MSE: {summary['training_mse']:.6f} DKK²")

        # 3. Ingestion: separat referenceindeks. Kun training.csv bruges her.
        client = OllamaClient()
        client.check_models()
        reference_index = ReferenceIndex(training_rows, client)

        # 4. LLM forudsiger samme inputs, uden adgang til regressionsresultater eller testfacit.
        records = []
        for distance, regression_prediction in zip(test_inputs, regression_predictions):
            retrieved_references = reference_index.retrieve(distance)
            reference_context = format_context(retrieved_references)
            rag_result = predict_with_llm(client, distance, reference_context)
            case = {"distance_km": distance, "retrieved": [
                {"chunk_id": reference.block.chunk_id, "text": reference.block.text,
                 "cosine_similarity": reference.score} for reference in retrieved_references
            ], "rag": rag_result}
            record = {"distance_km": distance, "regression_prediction": regression_prediction,
                      "llm_rag_prediction": rag_result["prediction"]}
            retrieval_log["cases"].append(case)
            save_log()
            if include_baseline:
                # Samme systemprompt og testinput, men tomt referencefelt.
                baseline_result = predict_with_llm(client, distance, "")
                case["baseline"] = baseline_result
                record["llm_baseline_prediction"] = baseline_result["prediction"]
                save_log()
            records.append(record)
            print(f"{distance:g} km: regression {regression_prediction:.2f}; LLM + RAG {rag_result['prediction']}")

        # 5. Evaluering: testfacit læses inde i evaluate_predictions, efter alle predictions.
        metrics = evaluate_predictions(records, test_inputs, include_baseline)
        save_results(records, metrics, RESULTS_DIRECTORY / "results.csv")
        plot_regression(regression_model, training_rows, records, RESULTS_DIRECTORY / "regression_plot.png")
        retrieval_log["mae_dkk"] = metrics
        retrieval_log["status"] = "complete"
        save_log()
        for record in records:
            print(record)
        for method, mae in metrics.items():
            print(f"{method}: MAE = {mae:.4f} DKK")
        print(f"Se results.csv, retrieval_log.json og regression_plot.png i {RESULTS_DIRECTORY}.")
    except (ModelError, ValueError, OSError, KeyError) as error:
        retrieval_log["status"] = "incomplete"
        retrieval_log["error"] = str(error)
        save_log()
        raise


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--baseline", action="store_true", help="Også LLM uden RAG (valgfrit)")
    args = parser.parse_args()
    try:
        run(args.baseline)
    except (ModelError, ValueError, OSError, KeyError) as error:
        parser.exit(1, f"Forsøget kunne ikke fuldføres: {error}\n")


if __name__ == "__main__":
    main()

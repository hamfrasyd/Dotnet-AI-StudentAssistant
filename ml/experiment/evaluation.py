"""Evaluering efter predictions: absolut fejl, MAE, resultattabel og graf."""
import csv
from pathlib import Path
from sklearn.linear_model import LinearRegression
from sklearn.metrics import mean_absolute_error
from .dataset import training_arrays, load_test_targets


def evaluate_predictions(records: list[dict], test_inputs: list[float], include_baseline: bool) -> dict[str, float]:
    """Sammenlign kun fulde forudsigelser på de samme hold-out cases."""
    methods = ["regression", "llm_rag"]
    if include_baseline:
        methods.append("llm_baseline")
    if any(record[method + "_prediction"] is None for record in records for method in methods):
        raise ValueError("Nogle LLM-svar er ikke tal. Se retrieval_log.json; gentag forsøget.")
    # Først nu læses facit. Det har aldrig været tilgængeligt for modellerne.
    test_targets = load_test_targets(test_inputs)
    for record in records:
        record["actual"] = test_targets[record["distance_km"]]
        for method in methods:
            record[method + "_absolute_error"] = abs(record["actual"] - record[method + "_prediction"])
    # MAE er gennemsnittet af absolutte fejl på fælles testcases (DKK).
    metrics = {}
    actual_targets = [record["actual"] for record in records]
    for method in methods:
        predictions = [record[method + "_prediction"] for record in records]
        metrics[method] = float(mean_absolute_error(actual_targets, predictions))
    return metrics


def save_results(records: list[dict], metrics: dict[str, float], output: Path) -> None:
    """Skriv faktiske targets, predictions og absolutte fejl til CSV."""
    field_names = ["distance_km", "actual"]
    for method in metrics:
        field_names.extend([method + "_prediction", method + "_absolute_error"])
    with output.open("w", newline="", encoding="utf-8") as file:
        writer = csv.DictWriter(file, fieldnames=field_names)
        writer.writeheader()
        writer.writerows(records)


def plot_regression(regression_model: LinearRegression, training_rows: list[dict[str, str]], records: list[dict], output: Path) -> None:
    """Vis træningsdata, den trænede linje og testfacit efter evaluering."""
    import matplotlib
    matplotlib.use("Agg")
    import matplotlib.pyplot as plt

    training_inputs, training_targets = training_arrays(training_rows)
    training_distances = [row[0] for row in training_inputs]
    line_distances = [min(training_distances), max(training_distances)]
    line_predictions = regression_model.predict([[distance] for distance in line_distances])
    figure, axes = plt.subplots(figsize=(7, 4))
    axes.scatter(training_distances, training_targets, label="Træningsdata")
    axes.plot(line_distances, line_predictions, label="OLS-regressionslinje")
    axes.scatter([record["distance_km"] for record in records], [record["actual"] for record in records], marker="x", label="Test-facit")
    axes.set(xlabel="Afstand (km)", ylabel="Pris (DKK)", title="Lineær regression – leveringspris")
    axes.legend()
    figure.tight_layout()
    figure.savefig(output, dpi=160)
    plt.close(figure)

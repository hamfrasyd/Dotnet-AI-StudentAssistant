"""Evaluering efter predictions: absolut fejl, MAE, resultattabel og graf."""

import csv
from pathlib import Path
from typing import Any

from sklearn.linear_model import LinearRegression
from sklearn.metrics import mean_absolute_error

from .dataset import prepare_training_data, load_test_targets


def evaluate_predictions(prediction_records: list[dict[str, Any]], test_inputs: list[float], include_baseline: bool) -> dict[str, float]:
    """Sammenlign kun fulde forudsigelser på de samme hold-out cases."""
    methods = ["regression", "llm_rag"]

    if include_baseline:
        methods.append("llm_baseline")

    has_missing_predictions = any(record[f"{method}_prediction"] is None for record in prediction_records for method in methods)

    if has_missing_predictions:
        raise ValueError("Nogle LLM-svar er ikke tal. Se retrieval_log.json; gentag forsøget.")

    # Først nu læses facit. Det har aldrig været tilgængeligt for modellerne.
    actual_salaries = load_test_targets(test_inputs)

    for record in prediction_records:
        actual_salary = actual_salaries[record["hours_worked"]]
        record["actual"] = actual_salary

        for method in methods:
            predicted_salary = record[f"{method}_prediction"]
            record[f"{method}_absolute_error"] = abs(actual_salary - predicted_salary)

    # MAE er gennemsnittet af absolutte fejl i DKK, ikke DKK² som MSE.
    mean_absolute_errors: dict[str, float] = {}
    actual_values = [record["actual"] for record in prediction_records]

    for method in methods:
        predicted_values = [record[f"{method}_prediction"] for record in prediction_records]
        mean_absolute_errors[method] = float(mean_absolute_error(actual_values, predicted_values))

    return mean_absolute_errors


def write_results(prediction_records: list[dict[str, Any]], mean_absolute_errors: dict[str, float], output_path: Path) -> None:
    """Skriv faktiske targets, predictions og absolutte fejl til CSV."""
    column_names = ["hours_worked", "actual"]

    for method in mean_absolute_errors:
        column_names.extend([f"{method}_prediction", f"{method}_absolute_error"])

    with output_path.open("w", newline="", encoding="utf-8") as csv_file:
        csv_writer = csv.DictWriter(csv_file, fieldnames=column_names)
        csv_writer.writeheader()
        csv_writer.writerows(prediction_records)


def plot_regression_model(regression_model: LinearRegression, training_rows: list[dict[str, str]], prediction_records: list[dict[str, Any]], output_path: Path) -> None:
    """Visualisér den trænede regressionslinje og testfacit efter evaluering."""
    import matplotlib

    matplotlib.use("Agg")  # Gem grafen uden at åbne et vindue.
    import matplotlib.pyplot as plt

    training_features, training_targets = prepare_training_data(training_rows)
    training_hours = [features[0] for features in training_features]
    line_hours = [min(training_hours), max(training_hours)]
    line_predictions = regression_model.predict([[hours_worked] for hours_worked in line_hours])
    test_hours = [record["hours_worked"] for record in prediction_records]
    test_targets = [record["actual"] for record in prediction_records]

    figure, axes = plt.subplots(figsize=(7, 4))
    axes.scatter(training_hours, training_targets, label="Træningsdata")
    axes.plot(line_hours, line_predictions, label="OLS-regressionslinje")
    axes.scatter(test_hours, test_targets, marker="x", label="Test-facit")
    axes.set(xlabel="Arbejdstimer", ylabel="Bruttoløn (DKK)", title="Lineær regression – bruttoløn")
    axes.legend()
    figure.tight_layout()
    figure.savefig(output_path, dpi=160)
    plt.close(figure)

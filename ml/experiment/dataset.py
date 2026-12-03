"""CSV-data og adskillelse mellem træning, hold-out inputs og testfacit."""

import csv
import math

from .config import DATA_DIRECTORY


def read_csv(file_name: str) -> list[dict[str, str]]:
    """Indlæs data fra forsøgets egen mappe, ikke fra C#-applikationen."""
    with (DATA_DIRECTORY / file_name).open(newline="", encoding="utf-8-sig") as csv_file:
        rows = list(csv.DictReader(csv_file))

    return rows


def prepare_training_data(training_rows: list[dict[str, str]]) -> tuple[list[list[float]], list[float]]:
    """Returnér features (X) og targets (y) i scikit-learns forventede format."""
    # X skal være en matrix, også når vi kun har én feature: arbejdstimer.
    training_features = [[float(row["hours_worked"])] for row in training_rows]
    training_targets = [float(row["salary_dkk"]) for row in training_rows]

    distinct_hours = {features[0] for features in training_features}
    has_finite_features = all(math.isfinite(features[0]) for features in training_features)
    has_finite_targets = all(math.isfinite(target) for target in training_targets)
    has_valid_training_data = len(distinct_hours) >= 2 and has_finite_features and has_finite_targets

    if not has_valid_training_data:
        raise ValueError("Træningsdata kræver mindst to forskellige, endelige timetal og endelige lønbeløb.")

    return training_features, training_targets


def load_test_inputs(training_rows: list[dict[str, str]]) -> list[float]:
    """Indlæs ukendte timetal, uden at læse testfacit."""
    test_inputs = [float(row["hours_worked"]) for row in read_csv("test_inputs_Unknown_prediction_cases.csv")]
    training_hours = {float(row["hours_worked"]) for row in training_rows}
    has_valid_test_inputs = bool(test_inputs) and len(set(test_inputs)) == len(test_inputs) and all(map(math.isfinite, test_inputs))

    if not has_valid_test_inputs:
        raise ValueError("Test-inputs skal være unikke, endelige tal.")

    overlapping_hours = training_hours.intersection(test_inputs)

    if overlapping_hours:
        raise ValueError("Træningsdata og test-inputs må ikke overlappe.")

    return test_inputs


def load_test_targets(test_inputs: list[float]) -> dict[float, float]:
    """Læs først facit efter alle forudsigelser, og kontrollér sammenhængen."""
    target_rows = read_csv("test_targets_Hidden_until_evaluation.csv")
    actual_salaries = {float(row["hours_worked"]): float(row["salary_dkk"]) for row in target_rows}
    has_matching_targets = len(actual_salaries) == len(target_rows) and set(actual_salaries) == set(test_inputs) and all(map(math.isfinite, actual_salaries.values()))

    if not has_matching_targets:
        raise ValueError("Test-facit skal matche test-inputs præcist.")

    return actual_salaries

"""CSV-data og adskillelse mellem træning, hold-out inputs og test-facit."""
import csv
import math
from .config import DATA_DIRECTORY


def read_csv(filename: str) -> list[dict[str, str]]:
    """Indlæs data fra forsøgets egen mappe, ikke fra C#-applikationen."""
    with (DATA_DIRECTORY / filename).open(newline="", encoding="utf-8-sig") as file:
        rows = list(csv.DictReader(file))
    return rows


def training_arrays(training_rows: list[dict[str, str]]) -> tuple[list[list[float]], list[float]]:
    """Konvertér kendte afstande og priser til X (features) og y (targets)."""
    # sklearn forventer en matrix X med én kolonne pr. feature.
    training_inputs = [[float(row["distance_km"])] for row in training_rows]
    training_targets = [float(row["delivery_cost_dkk"]) for row in training_rows]
    unique_distances = {row[0] for row in training_inputs}
    numerical_values = [row[0] for row in training_inputs] + training_targets
    if len(unique_distances) < 2 or not all(map(math.isfinite, numerical_values)):
        raise ValueError("Træningsdata kræver mindst to forskellige afstande og endelige tal.")
    return training_inputs, training_targets


def load_test_inputs(training_rows: list[dict[str, str]]) -> list[float]:
    """Test-inputs er ukendte afstande. Denne funktion læser ikke testfacit."""
    test_inputs = [float(row["distance_km"]) for row in read_csv("test_inputs.csv")]
    training_distances = {float(row["distance_km"]) for row in training_rows}
    if not test_inputs or len(set(test_inputs)) != len(test_inputs) or not all(map(math.isfinite, test_inputs)):
        raise ValueError("Test-inputs skal være unikke, endelige tal.")
    if training_distances.intersection(test_inputs):
        raise ValueError("Træningsdata og test-inputs må ikke overlappe.")
    return test_inputs


def load_test_targets(test_inputs: list[float]) -> dict[float, float]:
    """Kaldes først i evalueringen, efter alle forudsigelser er lavet."""
    target_rows = read_csv("test_targets.csv")
    test_targets = {float(row["distance_km"]): float(row["delivery_cost_dkk"]) for row in target_rows}
    if len(test_targets) != len(target_rows) or set(test_targets) != set(test_inputs) or not all(map(math.isfinite, test_targets.values())):
        raise ValueError("Test-facit skal matche test-inputs præcist.")
    return test_targets

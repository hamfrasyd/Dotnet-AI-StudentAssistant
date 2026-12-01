"""Traditionel Machine Learning: modeltræning, loss og predictions."""

from sklearn.linear_model import LinearRegression
from sklearn.metrics import mean_squared_error

from .dataset import prepare_training_data


def train_regression_model(training_rows: list[dict[str, str]]) -> LinearRegression:
    """Model Parameter Fitting: OLS minimerer summen af kvadrerede residualer."""
    training_features, training_targets = prepare_training_data(training_rows)
    regression_model = LinearRegression()

    # Coefficient (estimeret timeløn) og intercept læres fra træningsdata.
    # OLS bruger ikke et iterativt Gradient Descent-loop i dette forsøg.
    regression_model.fit(training_features, training_targets)

    return regression_model


def calculate_training_metrics(regression_model: LinearRegression, training_rows: list[dict[str, str]]) -> dict[str, int | float]:
    """Vis modellens lærte parametre og MSE-loss på træningsdata (DKK²)."""
    training_features, training_targets = prepare_training_data(training_rows)
    training_predictions = regression_model.predict(training_features)
    training_mse = mean_squared_error(training_targets, training_predictions)

    training_metrics = {
        "training_observations": len(training_targets),
        "coefficient": float(regression_model.coef_[0]),
        "intercept": float(regression_model.intercept_),
        "training_mse": float(training_mse),
    }

    return training_metrics


def predict_salaries(regression_model: LinearRegression, test_inputs: list[float]) -> list[float]:
    """Brug den allerede trænede model på ukendte timetal uden nyt fit."""
    test_features = [[hours_worked] for hours_worked in test_inputs]
    predictions = regression_model.predict(test_features)
    predicted_salaries = [float(prediction) for prediction in predictions]

    return predicted_salaries

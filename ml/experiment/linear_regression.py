"""Traditionel supervised learning: fitting, træningsfejl og predictions."""
from sklearn.linear_model import LinearRegression
from sklearn.metrics import mean_squared_error
from .dataset import training_arrays


def train_regression(training_rows: list[dict[str, str]]) -> LinearRegression:
    """Model Parameter Fitting: OLS minimerer summen af kvadrerede residualer."""
    training_inputs, training_targets = training_arrays(training_rows)
    regression_model = LinearRegression()
    # Her trænes modellen: coefficient a og intercept b findes ud fra træningsdata.
    # Dette er OLS, ikke et iterativt Gradient Descent-loop.
    regression_model.fit(training_inputs, training_targets)
    return regression_model


def training_summary(regression_model: LinearRegression, training_rows: list[dict[str, str]]) -> dict:
    """Vis de lærte parametre og MSE på træningsdata (DKK²)."""
    training_inputs, training_targets = training_arrays(training_rows)
    training_predictions = regression_model.predict(training_inputs)
    training_mse = mean_squared_error(training_targets, training_predictions)
    return {
        "training_observations": len(training_targets),
        "coefficient": float(regression_model.coef_[0]),
        "intercept": float(regression_model.intercept_),
        "training_mse": float(training_mse),
    }


def predict_costs(regression_model: LinearRegression, test_inputs: list[float]) -> list[float]:
    """Prediction på ukendte input: ingen test-targets anvendes."""
    predictions = regression_model.predict([[distance] for distance in test_inputs])
    return [float(prediction) for prediction in predictions]

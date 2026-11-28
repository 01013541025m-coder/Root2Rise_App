"""Flask API for the Smart Crop Recommendation System.

Predictions come from the Random Forest saved in crop_model.pkl.
This module does not choose a crop on its own.
"""

import math
from pathlib import Path

import joblib
import numpy as np
import pandas as pd
from flask import Flask, jsonify, request
from flask_cors import CORS

BASE_DIR = Path(__file__).resolve().parent
MODEL_PATH = BASE_DIR / "crop_model.pkl"

# Same order used when the forest was trained, and the same names the React form sends.
FEATURE_LIMITS = {
    "N": (0, 200),
    "P": (0, 200),
    "K": (0, 250),
    "temperature": (0, 55),
    "humidity": (0, 100),
    "ph": (0, 14),
    "rainfall": (0, 400),
}
FEATURE_ORDER = list(FEATURE_LIMITS)

app = Flask(__name__)
CORS(app)

model = None
feature_order = FEATURE_ORDER
model_error = None


def load_trained_model():
    """Load the estimator produced by train_model.py."""
    if not MODEL_PATH.is_file():
        raise FileNotFoundError(f"Trained model not found at {MODEL_PATH}. Run train_model.py first.")

    artifact = joblib.load(MODEL_PATH)
    if isinstance(artifact, dict) and "model" in artifact:
        estimator = artifact["model"]
        order = list(artifact.get("feature_order") or FEATURE_ORDER)
    else:
        estimator = artifact
        order = list(FEATURE_ORDER)

    if set(order) != set(FEATURE_ORDER):
        raise ValueError(f"Saved feature order does not match the seven expected inputs: {order}")
    if not hasattr(estimator, "predict"):
        raise TypeError("crop_model.pkl does not contain a scikit-learn model.")
    return estimator, order


def parse_measurement(name, raw, low, high):
    if raw is None:
        return None, f"{name} is required."
    if isinstance(raw, bool):
        return None, f"{name} must be a number."
    if isinstance(raw, (int, float)):
        number = float(raw)
    elif isinstance(raw, str):
        text = raw.strip()
        if not text:
            return None, f"{name} is required."
        try:
            number = float(text)
        except ValueError:
            return None, f"{name} must be a number."
    else:
        return None, f"{name} must be a number."

    if not math.isfinite(number):
        return None, f"{name} must be a finite number."
    if number < low or number > high:
        return None, f"{name} must be between {low} and {high}."
    return number, None


def validate_payload(payload):
    if not isinstance(payload, dict):
        return None, {"body": "JSON body must be an object with the seven measurements."}

    errors = {}
    parsed = {}
    for name, (low, high) in FEATURE_LIMITS.items():
        if name not in payload:
            errors[name] = f"{name} is required."
            continue
        number, message = parse_measurement(name, payload[name], low, high)
        if message:
            errors[name] = message
        else:
            parsed[name] = number
    return parsed, errors


def predict_crop(parsed):
    row = np.array([[parsed[name] for name in feature_order]], dtype=np.float64)
    frame = pd.DataFrame(row, columns=feature_order)
    prediction = model.predict(frame)[0]
    crop_name = str(prediction).strip()
    if not crop_name:
        raise RuntimeError("The model returned an empty crop name.")
    return crop_name


@app.get("/health")
@app.get("/api/health")
def health():
    if model is None:
        return jsonify({"status": "unavailable", "error": model_error or "The trained model is not loaded."}), 503
    return jsonify({"status": "ok"})


@app.post("/predict")
@app.post("/api/predict")
def predict():
    if model is None:
        return jsonify({"error": model_error or "The trained model is not loaded."}), 500

    payload = request.get_json(silent=True)
    if payload is None:
        return jsonify({"error": "Request body must be JSON."}), 400

    parsed, errors = validate_payload(payload)
    if errors:
        return jsonify({"error": " ".join(errors.values()), "fields": errors}), 400

    try:
        crop_name = predict_crop(parsed)
    except Exception:
        app.logger.exception("Prediction failed")
        return jsonify({"error": "The model could not produce a prediction."}), 500

    return jsonify({"predicted_crop": crop_name})


@app.errorhandler(404)
def not_found(_error):
    return jsonify({"error": "The requested endpoint was not found."}), 404


@app.errorhandler(405)
def method_not_allowed(_error):
    return jsonify({"error": "Method not allowed."}), 405


try:
    model, feature_order = load_trained_model()
except Exception as exc:
    model = None
    model_error = str(exc)
    app.logger.error("Could not load %s: %s", MODEL_PATH, exc)


if __name__ == "__main__":
    app.run(host="127.0.0.1", port=5050)

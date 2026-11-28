"""Train and evaluate the Root2Rise soil crop classifier from the reference CSV."""

from __future__ import annotations

import json
from pathlib import Path

import joblib
import pandas as pd
import sklearn
from sklearn.ensemble import RandomForestClassifier
from sklearn.metrics import (
    accuracy_score,
    classification_report,
    confusion_matrix,
    f1_score,
    precision_score,
    recall_score,
)
from sklearn.model_selection import StratifiedKFold, cross_val_score, train_test_split
from sklearn.pipeline import Pipeline

ROOT = Path(__file__).resolve().parents[2]
DATA_PATH = ROOT / "ML" / "Reference_Crop_Project" / "backend" / "dataset" / "Crop_recommendation.csv"
ARTIFACT_DIR = Path(__file__).resolve().parent / "artifacts"
MODEL_PATH = ARTIFACT_DIR / "soil_crop_pipeline.joblib"
REPORT_PATH = ARTIFACT_DIR / "evaluation.json"
FEATURE_ORDER = ["N", "P", "K", "temperature", "humidity", "ph", "rainfall"]
TARGET = "label"
RANDOM_STATE = 42


def load_data(path: Path = DATA_PATH) -> pd.DataFrame:
    if not path.is_file():
        raise FileNotFoundError(f"Reference dataset not found: {path}")
    data = pd.read_csv(path)
    data.columns = [str(column).strip() for column in data.columns]
    required = [*FEATURE_ORDER, TARGET]
    missing = [name for name in required if name not in data.columns]
    if missing:
        raise ValueError(f"Missing required dataset columns: {missing}")
    if data[required].isna().any().any():
        raise ValueError("Required model columns contain missing values.")
    if not all(pd.api.types.is_numeric_dtype(data[name]) for name in FEATURE_ORDER):
        raise ValueError("All input features must be numeric.")
    if data[TARGET].astype(str).str.strip().eq("").any():
        raise ValueError("Target labels must not be empty.")
    return data.loc[:, required].copy()


def create_pipeline() -> Pipeline:
    # The inputs are numeric, the inspected CSV has no missing values, and a
    # Random Forest does not need scaling. Column order is fixed separately.
    return Pipeline(
        [("classifier", RandomForestClassifier(n_estimators=100, random_state=RANDOM_STATE, n_jobs=-1))]
    )


def train_and_evaluate(data: pd.DataFrame) -> tuple[Pipeline, dict]:
    x = data.loc[:, FEATURE_ORDER]
    y = data[TARGET].astype(str).str.strip()
    x_train, x_test, y_train, y_test = train_test_split(
        x, y, test_size=0.2, random_state=RANDOM_STATE, stratify=y
    )

    # Cross-validation is confined to the training partition; the holdout is
    # not used to select or fit the estimator.
    cv = StratifiedKFold(n_splits=5, shuffle=True, random_state=RANDOM_STATE)
    cv_scores = cross_val_score(create_pipeline(), x_train, y_train, cv=cv, scoring="accuracy", n_jobs=-1)
    pipeline = create_pipeline()
    pipeline.fit(x_train, y_train)
    train_predictions = pipeline.predict(x_train)
    predictions = pipeline.predict(x_test)
    labels = sorted(y.unique())
    matrix = confusion_matrix(y_test, predictions, labels=labels)

    report = {
        "dataset": str(DATA_PATH.relative_to(ROOT)),
        "rows": int(len(data)),
        "features": FEATURE_ORDER,
        "target": TARGET,
        "classes": labels,
        "split": {"test_size": 0.2, "random_state": RANDOM_STATE, "stratified": True},
        "training": {
            "estimator": "RandomForestClassifier",
            "n_estimators": 100,
            "training_accuracy": float(accuracy_score(y_train, train_predictions)),
            "training_weighted_precision": float(precision_score(y_train, train_predictions, average="weighted", zero_division=0)),
            "training_weighted_recall": float(recall_score(y_train, train_predictions, average="weighted", zero_division=0)),
            "training_weighted_f1": float(f1_score(y_train, train_predictions, average="weighted", zero_division=0)),
        },
        "holdout": {
            "rows": int(len(y_test)),
            "accuracy": float(accuracy_score(y_test, predictions)),
            "weighted_precision": float(precision_score(y_test, predictions, average="weighted", zero_division=0)),
            "weighted_recall": float(recall_score(y_test, predictions, average="weighted", zero_division=0)),
            "weighted_f1": float(f1_score(y_test, predictions, average="weighted", zero_division=0)),
            "classification_report": classification_report(y_test, predictions, labels=labels, output_dict=True, zero_division=0),
            "confusion_matrix_labels": labels,
            "confusion_matrix": matrix.tolist(),
        },
        "training_partition_5_fold_accuracy": {
            "mean": float(cv_scores.mean()),
            "standard_deviation": float(cv_scores.std()),
            "folds": [float(score) for score in cv_scores],
        },
        "preprocessing": "No scaling or imputation: all seven inputs are numeric, the source CSV has no missing values, and the classifier is a Random Forest. The fitted estimator is stored in a scikit-learn Pipeline; feature order is stored in the artifact.",
        "leakage_controls": [
            "Stratified holdout split is created before fitting.",
            "Cross-validation is performed only on the training partition.",
            "No feature selection, scaling, or imputation is fitted using the full dataset.",
            "The inspected dataset had zero exact duplicate rows and zero missing values.",
        ],
        "sklearn_version": sklearn.__version__,
    }
    return pipeline, report


def main() -> None:
    data = load_data()
    pipeline, report = train_and_evaluate(data)
    ARTIFACT_DIR.mkdir(parents=True, exist_ok=True)
    joblib.dump({"pipeline": pipeline, "feature_order": FEATURE_ORDER, "target": TARGET}, MODEL_PATH)
    REPORT_PATH.write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(json.dumps({"model_path": str(MODEL_PATH), "report_path": str(REPORT_PATH), **report}, indent=2))


if __name__ == "__main__":
    main()

"""Train the Smart Crop Recommendation Random Forest on the Kaggle dataset.

The CSV is read from backend/dataset/Crop_recommendation.csv. This script does
not synthesize rows and does not invent a prediction.
"""

from pathlib import Path

import joblib
import pandas as pd
from sklearn.ensemble import RandomForestClassifier
from sklearn.metrics import (
    accuracy_score,
    classification_report,
    confusion_matrix,
    f1_score,
    precision_score,
    recall_score,
)
from sklearn.model_selection import train_test_split

BASE_DIR = Path(__file__).resolve().parent
DATA_PATH = BASE_DIR / "dataset" / "Crop_recommendation.csv"
MODEL_PATH = BASE_DIR / "crop_model.pkl"

FEATURE_ORDER = ["N", "P", "K", "temperature", "humidity", "ph", "rainfall"]
TARGET_COLUMN = "label"
RANDOM_STATE = 42
TEST_SIZE = 0.2


def load_dataset(path):
    if not path.is_file():
        raise FileNotFoundError(
            f"Dataset not found at {path}. Place the Kaggle Crop Recommendation CSV there before training."
        )
    dataset = pd.read_csv(path)
    dataset.columns = [column.strip() for column in dataset.columns]
    return dataset


def explore_dataset(dataset):
    print("=== Dataset overview ===")
    print(f"Rows: {dataset.shape[0]}")
    print(f"Columns: {dataset.shape[1]}")
    print(f"Column names: {list(dataset.columns)}")
    print("\nFirst five records:")
    print(dataset.head().to_string(index=False))

    print("\n=== Missing values ===")
    missing = dataset.isna().sum()
    print(missing.to_string())
    print(f"Total missing values: {int(missing.sum())}")

    print("\n=== Duplicate records ===")
    duplicate_count = int(dataset.duplicated().sum())
    print(f"Duplicate rows: {duplicate_count}")

    print("\n=== Dataset information ===")
    dataset.info()

    print("\n=== Crop class distribution ===")
    distribution = dataset[TARGET_COLUMN].value_counts().sort_index()
    print(distribution.to_string())
    print(f"Distinct crops: {distribution.size}")
    return duplicate_count


def validate_columns(dataset):
    missing_columns = [column for column in [*FEATURE_ORDER, TARGET_COLUMN] if column not in dataset.columns]
    if missing_columns:
        raise ValueError(f"The dataset is missing required columns: {missing_columns}")


def train_and_evaluate(dataset):
    features = dataset.loc[:, FEATURE_ORDER]
    target = dataset[TARGET_COLUMN]

    x_train, x_test, y_train, y_test = train_test_split(
        features,
        target,
        test_size=TEST_SIZE,
        random_state=RANDOM_STATE,
        stratify=target,
    )

    model = RandomForestClassifier(n_estimators=100, random_state=RANDOM_STATE)
    model.fit(x_train, y_train)
    predictions = model.predict(x_test)

    accuracy = accuracy_score(y_test, predictions)
    precision = precision_score(y_test, predictions, average="weighted", zero_division=0)
    recall = recall_score(y_test, predictions, average="weighted", zero_division=0)
    f1 = f1_score(y_test, predictions, average="weighted", zero_division=0)
    labels = sorted(target.unique())
    matrix = confusion_matrix(y_test, predictions, labels=labels)

    print("\n=== Training split ===")
    print(f"Training rows: {len(x_train)}")
    print(f"Testing rows: {len(x_test)}")
    print(f"Feature order: {FEATURE_ORDER}")

    print("\n=== Evaluation on the test set ===")
    print(f"Accuracy:  {accuracy:.4f}")
    print(f"Precision: {precision:.4f} (weighted)")
    print(f"Recall:    {recall:.4f} (weighted)")
    print(f"F1-score:  {f1:.4f} (weighted)")

    print("\n=== Classification report ===")
    print(classification_report(y_test, predictions, digits=4, zero_division=0))

    print("=== Confusion matrix ===")
    matrix_frame = pd.DataFrame(matrix, index=labels, columns=labels)
    print(matrix_frame.to_string())

    return model, {
        "accuracy": accuracy,
        "precision_weighted": precision,
        "recall_weighted": recall,
        "f1_weighted": f1,
    }


def save_model(model):
    artifact = {
        "model": model,
        "feature_order": FEATURE_ORDER,
        "target": TARGET_COLUMN,
    }
    joblib.dump(artifact, MODEL_PATH)
    print(f"\nSaved model to {MODEL_PATH}")


def main():
    print("Smart Crop Recommendation System — Random Forest training")
    print(f"Dataset: {DATA_PATH}\n")

    dataset = load_dataset(DATA_PATH)
    validate_columns(dataset)
    duplicate_count = explore_dataset(dataset)

    if duplicate_count:
        before = len(dataset)
        dataset = dataset.drop_duplicates().reset_index(drop=True)
        print(f"\nRemoved {before - len(dataset)} duplicate rows before training.")

    missing_rows = int(dataset[FEATURE_ORDER + [TARGET_COLUMN]].isna().any(axis=1).sum())
    if missing_rows:
        before = len(dataset)
        dataset = dataset.dropna(subset=FEATURE_ORDER + [TARGET_COLUMN]).reset_index(drop=True)
        print(f"Removed {before - len(dataset)} rows with missing values before training.")

    model, _metrics = train_and_evaluate(dataset)
    save_model(model)


if __name__ == "__main__":
    main()

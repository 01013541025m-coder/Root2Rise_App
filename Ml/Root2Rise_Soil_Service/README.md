# Root2Rise Soil Recommendation service

This service trains and serves the only real ML feature in Root2Rise. It uses the existing, unchanged CSV at `../Reference_Crop_Project/backend/dataset/Crop_recommendation.csv`.

## Local setup

Use Python 3.13. Create a virtual environment and install the pinned dependencies:

```powershell
python -m venv ML\Root2Rise_Soil_Service\.venv
ML\Root2Rise_Soil_Service\.venv\Scripts\python.exe -m pip install -r ML\Root2Rise_Soil_Service\requirements.txt
```

Train/evaluate from the repository root when intentionally regenerating the artifact:

```powershell
ML\Root2Rise_Soil_Service\.venv\Scripts\python.exe ML\Root2Rise_Soil_Service\train_model.py
```

The trainer writes `artifacts/soil_crop_pipeline.joblib` and `artifacts/evaluation.json`. It uses a stratified 80/20 holdout, five-fold cross-validation limited to the training partition, and a 100-tree Random Forest. It does not alter or copy the reference CSV.

Run the service on `127.0.0.1:8000`:

```powershell
Set-Location ML\Root2Rise_Soil_Service
.\.venv\Scripts\python.exe -m uvicorn app:app --host 127.0.0.1 --port 8000
```

The health endpoint is `GET /health`; `POST /predict` accepts `N`, `P`, `K`, `temperature`, `humidity`, `ph`, and `rainfall`, and returns one `{ "predicted_crop": "..." }`. Inputs are checked for schema, finiteness, and the documented service ranges. Root2Rise's ASP.NET API proxies the browser request, so the browser does not call this service directly.

## Model notes

The feature values are numeric; the inspected source CSV has no missing rows, and Random Forest does not require scaling. No fitted imputer/scaler is required. A scikit-learn `Pipeline` plus its fixed feature order and target name are stored together in the artifact.

The held-out set contains 440 records. Accuracy is 99.55%; weighted precision 99.57%; weighted recall 99.55%; weighted F1 99.55%. Training accuracy is 100%, and five-fold training-partition cross-validation accuracy averages 99.375% (standard deviation 0.607 percentage points). This indicates a small train/holdout gap, but the result is limited to this dataset and random split; it is not evidence of real-world agronomic performance. The full per-class report and confusion matrix are in `artifacts/evaluation.json`.

The artifact is Python/scikit-learn version-sensitive. The pinned `requirements.txt` should be used when loading or retraining it. Do not load model artifacts from untrusted sources.

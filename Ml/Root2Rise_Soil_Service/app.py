"""FastAPI boundary for the trained Root2Rise crop recommendation pipeline."""

from __future__ import annotations

import math
import os
from contextlib import asynccontextmanager
from pathlib import Path
from typing import Annotated

import joblib
import pandas as pd
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, ConfigDict, Field

BASE_DIR = Path(__file__).resolve().parent
MODEL_PATH = Path(os.environ.get("ROOT2RISE_SOIL_MODEL_PATH", BASE_DIR / "artifacts" / "soil_crop_pipeline.joblib"))
FEATURE_ORDER = ["N", "P", "K", "temperature", "humidity", "ph", "rainfall"]
FEATURE_BOUNDS = {
    "N": (0, 200),
    "P": (0, 200),
    "K": (0, 250),
    "temperature": (0, 55),
    "humidity": (0, 100),
    "ph": (0, 14),
    "rainfall": (0, 400),
}


class SoilFeatures(BaseModel):
    model_config = ConfigDict(extra="forbid")

    N: Annotated[float, Field(ge=0, le=200)]
    P: Annotated[float, Field(ge=0, le=200)]
    K: Annotated[float, Field(ge=0, le=250)]
    temperature: Annotated[float, Field(ge=0, le=55)]
    humidity: Annotated[float, Field(ge=0, le=100)]
    ph: Annotated[float, Field(ge=0, le=14)]
    rainfall: Annotated[float, Field(ge=0, le=400)]


def values_frame(values: SoilFeatures) -> pd.DataFrame:
    row = values.model_dump()
    for key, number in row.items():
        if not math.isfinite(number):
            raise HTTPException(status_code=422, detail=f"{key} must be a finite number")
    return pd.DataFrame([[row[key] for key in FEATURE_ORDER]], columns=FEATURE_ORDER)


@asynccontextmanager
async def lifespan(application: FastAPI):
    application.state.pipeline = None
    application.state.model_error = None
    if MODEL_PATH.is_file():
        try:
            artifact = joblib.load(MODEL_PATH)
            order = artifact.get("feature_order")
            pipeline = artifact.get("pipeline")
            if order != FEATURE_ORDER or not callable(getattr(pipeline, "predict", None)):
                raise ValueError("Model artifact schema or estimator is invalid")
            application.state.pipeline = pipeline
        except Exception as exc:  # API reports unavailable; it never fabricates output.
            application.state.model_error = str(exc)
    else:
        application.state.model_error = "Trained model artifact is missing."
    yield


app = FastAPI(title="Root2Rise Soil Recommendation", version="1.0.0", lifespan=lifespan)


@app.get("/health")
def health():
    if app.state.pipeline is None:
        raise HTTPException(status_code=503, detail="Soil model unavailable")
    return {"status": "ok"}


@app.post("/predict")
def predict(features: SoilFeatures):
    pipeline = app.state.pipeline
    if pipeline is None:
        raise HTTPException(status_code=503, detail="Soil model unavailable")
    try:
        frame = values_frame(features)
        crop = str(pipeline.predict(frame)[0]).strip()
        if not crop:
            raise ValueError("Empty crop label returned by estimator")
        return {"predicted_crop": crop}
    except HTTPException:
        raise
    except Exception as exc:
        raise HTTPException(status_code=500, detail="Soil model prediction failed") from exc

"""Eğitilmiş sınıflandırıcı için yerelde çalışan FastAPI demosu."""

from contextlib import asynccontextmanager
from typing import Annotated, Literal

import joblib
import pandas as pd
from fastapi import FastAPI, Request
from pydantic import BaseModel, ConfigDict, Field

from model import MODEL_YOLU, SINIFLAR

EvetHayir = Literal["yes", "no"]
Siklik = Literal["no", "Sometimes", "Frequently", "Always"]


class Kisi(BaseModel):
    model_config = ConfigDict(
        extra="forbid",
        allow_inf_nan=False,
        json_schema_extra={
            "examples": [{
                "Gender": "Female",
                "Age": 25,
                "Height": 1.64,
                "Weight": 87,
                "family_history_with_overweight": "yes",
                "FAVC": "yes",
                "FCVC": 2,
                "NCP": 3,
                "CAEC": "Sometimes",
                "SMOKE": "no",
                "CH2O": 2,
                "SCC": "no",
                "FAF": 1,
                "TUE": 1,
                "CALC": "no",
                "MTRANS": "Public_Transportation",
            }]
        },
    )

    Gender: Literal["Female", "Male"]
    Age: Annotated[float, Field(gt=0)]
    Height: Annotated[float, Field(gt=0, description="Boy (metre)")]
    Weight: Annotated[float, Field(gt=0, description="Kilo (kg)")]
    family_history_with_overweight: EvetHayir
    FAVC: EvetHayir
    FCVC: Annotated[float, Field(ge=1, le=3)]
    NCP: Annotated[float, Field(ge=1, le=4)]
    CAEC: Siklik
    SMOKE: EvetHayir
    CH2O: Annotated[float, Field(ge=1, le=3)]
    SCC: EvetHayir
    FAF: Annotated[float, Field(ge=0, le=3)]
    TUE: Annotated[float, Field(ge=0, le=2)]
    CALC: Siklik
    MTRANS: Literal["Automobile", "Bike", "Motorbike", "Public_Transportation", "Walking"]


class Tahmin(BaseModel):
    sinif: str
    sinif_tr: str
    model: str


@asynccontextmanager
async def yasam_dongusu(app: FastAPI):
    if not MODEL_YOLU.is_file():
        raise RuntimeError("Modeli oluşturmak için önce python model.py komutunu çalıştırın.")
    app.state.egitim = joblib.load(MODEL_YOLU)
    yield


app = FastAPI(title="Obezite Seviyesi Sınıflandırması", lifespan=yasam_dongusu)


@app.get("/health")
def durum() -> dict[str, str]:
    return {"durum": "hazir"}


@app.post("/predict", response_model=Tahmin)
def tahmin_et(kisi: Kisi, request: Request) -> Tahmin:
    egitim = request.app.state.egitim
    satir = pd.DataFrame([kisi.model_dump()], columns=egitim["model"].feature_names_in_)
    sinif = str(egitim["model"].predict(satir)[0])
    return Tahmin(sinif=sinif, sinif_tr=SINIFLAR[sinif], model=egitim["ad"])

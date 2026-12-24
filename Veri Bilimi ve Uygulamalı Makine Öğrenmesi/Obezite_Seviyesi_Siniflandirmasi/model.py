"""UCI 544 veri setiyle yedi sınıflı model karşılaştırması."""

from pathlib import Path

import joblib
import pandas as pd
from sklearn.compose import ColumnTransformer, make_column_selector
from sklearn.dummy import DummyClassifier
from sklearn.metrics import accuracy_score, f1_score
from sklearn.model_selection import GridSearchCV, StratifiedGroupKFold
from sklearn.naive_bayes import GaussianNB
from sklearn.neighbors import KNeighborsClassifier
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import OneHotEncoder, StandardScaler
from sklearn.tree import DecisionTreeClassifier

PROJE = Path(__file__).resolve().parent
VERI_YOLU = PROJE / "data" / "obesity_cleaned.csv"
MODEL_YOLU = PROJE / "modeller" / "obezite_modeli.joblib"
HEDEF = "NObeyesdad"
OLCUMLER = ["Height", "Weight"]
TOHUM = 42

SINIFLAR = {
    "Insufficient_Weight": "Yetersiz kilo",
    "Normal_Weight": "Normal kilo",
    "Overweight_Level_I": "Fazla kilo I",
    "Overweight_Level_II": "Fazla kilo II",
    "Obesity_Type_I": "Obezite Tip I",
    "Obesity_Type_II": "Obezite Tip II",
    "Obesity_Type_III": "Obezite Tip III",
}


def veri_bol(veri):
    """Sınıf oranlarını gözetir ve eşleşen ölçümsüz profilleri birlikte tutar."""
    x = veri.drop(columns=HEDEF)
    y = veri[HEDEF]
    gruplar = pd.util.hash_pandas_object(x.drop(columns=OLCUMLER), index=False)
    bolucu = StratifiedGroupKFold(n_splits=5, shuffle=True, random_state=TOHUM)
    egitim, test = next(bolucu.split(x, y, gruplar))
    return x.iloc[egitim], x.iloc[test], y.iloc[egitim], y.iloc[test], gruplar.iloc[egitim]


def model_ara(x_egitim, y_egitim, gruplar):
    """Hiperparametreleri yalnızca eğitim verisindeki beş katla karşılaştırır."""
    modeller = {
        "Karar Ağacı": (
            DecisionTreeClassifier(random_state=TOHUM),
            {"model__max_depth": [4, 8, 12, None], "model__min_samples_leaf": [1, 3, 6]},
            "passthrough",
        ),
        "KNN": (
            KNeighborsClassifier(),
            {"model__n_neighbors": [3, 5, 11, 21], "model__weights": ["uniform", "distance"]},
            StandardScaler(),
        ),
        "Gaussian Naive Bayes": (
            GaussianNB(),
            {"model__var_smoothing": [1e-9, 1e-6, 1e-3, 1e-2]},
            StandardScaler(),
        ),
    }
    cv = StratifiedGroupKFold(n_splits=5, shuffle=True, random_state=TOHUM)
    aramalar = {}
    for ad, (model, parametreler, olcekleme) in modeller.items():
        on_isleme = ColumnTransformer(
            [
                ("sayisal", olcekleme, make_column_selector(dtype_include="number")),
                (
                    "kategorik",
                    OneHotEncoder(handle_unknown="ignore", sparse_output=False),
                    make_column_selector(dtype_exclude="number"),
                ),
            ],
            sparse_threshold=0,
        )
        boru_hatti = Pipeline([("on_isleme", on_isleme), ("model", model)])
        arama = GridSearchCV(
            boru_hatti, parametreler, scoring="f1_macro", cv=cv,
            return_train_score=True, error_score="raise",
        )
        aramalar[ad] = arama.fit(x_egitim, y_egitim, groups=gruplar)
    return aramalar


def degerlendir(x_egitim, x_test, y_egitim, y_test, gruplar):
    """Aynı test setinde iki özellik grubunu ve çoğunluk taban çizgisini ölçer."""
    taban = DummyClassifier(strategy="most_frequent").fit(x_egitim, y_egitim)
    taban_tahmin = taban.predict(x_test)
    sonuclar = [{
        "Senaryo": "Taban çizgisi",
        "Model": "Çoğunluk sınıfı",
        "Eğitim Macro F1": float("nan"),
        "CV Macro F1": float("nan"),
        "CV Std": float("nan"),
        "Eğitim−CV farkı": float("nan"),
        "Test Accuracy": accuracy_score(y_test, taban_tahmin),
        "Test Macro F1": f1_score(y_test, taban_tahmin, average="macro"),
        "Parametreler": {},
    }]
    secilenler = {}
    for senaryo, sutunlar in {
        "Boy ve kilo dahil": x_egitim.columns,
        "Boy ve kilo hariç": x_egitim.columns.drop(OLCUMLER),
    }.items():
        aramalar = model_ara(x_egitim[sutunlar], y_egitim, gruplar)
        en_iyi_ad = max(aramalar, key=lambda ad: aramalar[ad].best_score_)
        for ad, arama in aramalar.items():
            tahmin = arama.predict(x_test[sutunlar])
            sira = arama.best_index_
            egitim_f1 = arama.cv_results_["mean_train_score"][sira]
            sonuclar.append({
                "Senaryo": senaryo,
                "Model": ad,
                "Eğitim Macro F1": egitim_f1,
                "CV Macro F1": arama.best_score_,
                "CV Std": arama.cv_results_["std_test_score"][sira],
                "Eğitim−CV farkı": egitim_f1 - arama.best_score_,
                "Test Accuracy": accuracy_score(y_test, tahmin),
                "Test Macro F1": f1_score(y_test, tahmin, average="macro"),
                "Parametreler": {
                    anahtar.removeprefix("model__"): deger
                    for anahtar, deger in arama.best_params_.items()
                },
            })
            if ad == en_iyi_ad:
                secilenler[senaryo] = (ad, arama.best_estimator_, tahmin)
    return pd.DataFrame(sonuclar), secilenler


def projeyi_calistir():
    veri = pd.read_csv(VERI_YOLU)
    x_egitim, x_test, y_egitim, y_test, gruplar = veri_bol(veri)
    sonuclar, secilenler = degerlendir(x_egitim, x_test, y_egitim, y_test, gruplar)
    ad, model, _ = secilenler["Boy ve kilo dahil"]
    MODEL_YOLU.parent.mkdir(exist_ok=True)
    joblib.dump({"ad": ad, "model": model}, MODEL_YOLU)
    return sonuclar, secilenler, y_test


if __name__ == "__main__":
    sonuclar, _, _ = projeyi_calistir()
    print(sonuclar.round(4).to_string(index=False))
    print(f"API modeli: {MODEL_YOLU.relative_to(PROJE)}")

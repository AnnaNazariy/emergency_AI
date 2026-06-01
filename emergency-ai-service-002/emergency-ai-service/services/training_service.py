import csv
import threading
from datetime import datetime
from pathlib import Path

import pandas as pd

from data.sample_rules import EVENT_TYPES, URGENCY_LEVELS
from training.train_models import train_all_models
from services.trained_classifier import clear_trained_model_cache


REAL_SAMPLES_PATH = Path("data/real_training_samples.csv")

_training_status = {
    "is_training": False,
    "last_started_at": None,
    "last_finished_at": None,
    "last_error": None,
    "message": "Навчання ще не запускалось."
}


def validate_training_sample(text: str, event_type: str, urgency_level: str):
    if not text or not text.strip():
        raise ValueError("Текст прикладу не може бути порожнім.")

    if event_type not in EVENT_TYPES or event_type == "unknown":
        raise ValueError("Невідомий тип події.")

    if urgency_level not in URGENCY_LEVELS:
        raise ValueError("Невідомий рівень терміновості.")


def append_training_sample(text: str, event_type: str, urgency_level: str):
    validate_training_sample(text, event_type, urgency_level)

    file_exists = REAL_SAMPLES_PATH.exists()
    REAL_SAMPLES_PATH.parent.mkdir(parents=True, exist_ok=True)

    with REAL_SAMPLES_PATH.open("a", encoding="utf-8", newline="") as file:
        writer = csv.DictWriter(
            file,
            fieldnames=["text", "event_type", "urgency_level", "created_at"]
        )

        if not file_exists:
            writer.writeheader()

        writer.writerow({
            "text": text.strip(),
            "event_type": event_type,
            "urgency_level": urgency_level,
            "created_at": datetime.utcnow().isoformat()
        })


def get_training_samples_info():
    if not REAL_SAMPLES_PATH.exists():
        return {
            "real_samples_count": 0,
            "event_type_counts": {},
            "urgency_level_counts": {}
        }

    df = pd.read_csv(REAL_SAMPLES_PATH)

    return {
        "real_samples_count": int(len(df)),
        "event_type_counts": df["event_type"].value_counts().to_dict(),
        "urgency_level_counts": df["urgency_level"].value_counts().to_dict()
    }


def get_training_status():
    return _training_status


def _train_background():
    global _training_status

    try:
        _training_status["is_training"] = True
        _training_status["last_started_at"] = datetime.utcnow().isoformat()
        _training_status["last_finished_at"] = None
        _training_status["last_error"] = None
        _training_status["message"] = "Навчання виконується."

        train_all_models()
        clear_trained_model_cache()

        _training_status["message"] = "Навчання завершено успішно. Моделі оновлено."

    except Exception as ex:
        _training_status["last_error"] = str(ex)
        _training_status["message"] = "Помилка під час навчання."

    finally:
        _training_status["is_training"] = False
        _training_status["last_finished_at"] = datetime.utcnow().isoformat()


def start_training():
    if _training_status["is_training"]:
        return {
            "started": False,
            "message": "Навчання вже виконується."
        }

    thread = threading.Thread(target=_train_background, daemon=True)
    thread.start()

    return {
        "started": True,
        "message": "Навчання запущено у фоновому режимі."
    }
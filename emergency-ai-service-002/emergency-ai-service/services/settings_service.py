import json
from pathlib import Path


SETTINGS_PATH = Path("data/settings.json")

DEFAULT_SETTINGS = {
    "default_classifier_mode": "trained",
    "confidence_warning_threshold": 0.6,
    "address_extraction_enabled": True,
    "training_api_enabled": True
}


ALLOWED_CLASSIFIER_MODES = ["trained", "zero_shot"]


def ensure_settings_file():
    SETTINGS_PATH.parent.mkdir(parents=True, exist_ok=True)

    if not SETTINGS_PATH.exists():
        save_settings(DEFAULT_SETTINGS)


def get_settings():
    ensure_settings_file()

    with SETTINGS_PATH.open("r", encoding="utf-8") as file:
        settings = json.load(file)

    for key, value in DEFAULT_SETTINGS.items():
        if key not in settings:
            settings[key] = value

    return settings


def validate_settings(settings: dict):
    mode = settings.get("default_classifier_mode")

    if mode not in ALLOWED_CLASSIFIER_MODES:
        raise ValueError("default_classifier_mode має бути trained або zero_shot.")

    threshold = settings.get("confidence_warning_threshold")

    if threshold is None or threshold < 0 or threshold > 1:
        raise ValueError("confidence_warning_threshold має бути в межах від 0 до 1.")

    if not isinstance(settings.get("address_extraction_enabled"), bool):
        raise ValueError("address_extraction_enabled має бути true або false.")

    if not isinstance(settings.get("training_api_enabled"), bool):
        raise ValueError("training_api_enabled має бути true або false.")


def save_settings(settings: dict):
    validate_settings(settings)

    SETTINGS_PATH.parent.mkdir(parents=True, exist_ok=True)

    with SETTINGS_PATH.open("w", encoding="utf-8") as file:
        json.dump(settings, file, ensure_ascii=False, indent=2)

    return settings


def update_settings(new_settings: dict):
    current = get_settings()

    updated = {
        **current,
        **new_settings
    }

    return save_settings(updated)
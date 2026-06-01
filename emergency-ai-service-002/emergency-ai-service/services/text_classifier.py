import re

from data.sample_rules import EVENT_TYPES
from services.transformer_classifier import predict_with_transformer
from services.trained_classifier import predict_with_trained_model
from services.settings_service import get_settings


def extract_address(text: str) -> str | None:
    settings = get_settings()

    if not settings["address_extraction_enabled"]:
        return None

    patterns = [
        r"(?:на\s+)?вулиц[іяі]\s+[А-ЯІЇЄҐA-Z][\wʼ'’\- ]+\s+\d+[А-Яа-яA-Za-z]?",
        r"(?:вул\.?|вулиця)\s+[А-ЯІЇЄҐA-Z][\wʼ'’\- ]+\s+\d+[А-Яа-яA-Za-z]?",
        r"(?:на\s+)?проспект[і]?\s+[А-ЯІЇЄҐA-Z][\wʼ'’\- ]+\s+\d+[А-Яа-яA-Za-z]?",
        r"(?:просп\.?)\s+[А-ЯІЇЄҐA-Z][\wʼ'’\- ]+\s+\d+[А-Яа-яA-Za-z]?",
        r"(?:на\s+)?площ[аі]\s+[А-ЯІЇЄҐA-Z][\wʼ'’\- ]+\s+\d*[А-Яа-яA-Za-z]?",
        r"(?:біля|поруч з|поблизу)\s+[А-ЯІЇЄҐA-Zа-яіїєґ][\wʼ'’\- ]+",
        r"(?:у|в)\s+центр[і]?\s+міста",
        r"(?:у|в)\s+під'?їзд[і]?",
        r"(?:у|в)\s+квартир[і]?",
        r"(?:у|в)\s+будинку",
        r"(?:у|в)\s+підвал[і]?"
    ]

    for pattern in patterns:
        match = re.search(pattern, text, re.IGNORECASE)

        if match:
            address = match.group(0).strip(" ,.:")

            stop_words = [
                " горить", " сталася", " чути", " сильний", " сильна",
                " видно", " люди", " мешканці", " сусіди", " потрібна",
                " є ", " вода", " запах", " дим"
            ]

            for stop_word in stop_words:
                index = address.lower().find(stop_word)

                if index != -1:
                    address = address[:index].strip(" ,.:")

            return address

    return None


def build_reasons(result: dict, model_name: str):
    event_type = result["event_type"]

    if event_type in EVENT_TYPES:
        event_type_uk = EVENT_TYPES[event_type]
    else:
        event_type_uk = "Невідомий тип події"

    return [
        f"{model_name} визначила тип події: {event_type_uk}",
        f"{model_name} визначила рівень терміновості: {result['urgency_level']}",
        f"впевненість класифікації типу події: {result['event_confidence']}",
        f"впевненість класифікації терміновості: {result['urgency_confidence']}"
    ]


def build_analysis_response(text: str, result: dict, model_name: str):
    detected_address = extract_address(text)

    event_type = result["event_type"]

    if event_type not in EVENT_TYPES:
        event_type = "unknown"

    return {
        "transcript": text,
        "event_type": event_type,
        "event_type_uk": EVENT_TYPES[event_type],
        "urgency_level": result["urgency_level"],
        "confidence": result["confidence"],
        "detected_address": detected_address,
        "urgency_reasons": build_reasons(result, model_name),
        "classifier_type": result["classifier_type"]
    }


def analyze_text_zero_shot(text: str):
    result = predict_with_transformer(text)

    return build_analysis_response(
        text=text,
        result=result,
        model_name="Zero-shot XLM-RoBERTa"
    )


def analyze_text_trained(text: str):
    result = predict_with_trained_model(text)

    return build_analysis_response(
        text=text,
        result=result,
        model_name="Fine-tuned XLM-RoBERTa"
    )


def analyze_text(text: str):
    settings = get_settings()
    mode = settings["default_classifier_mode"]

    if mode == "zero_shot":
        return analyze_text_zero_shot(text)

    return analyze_text_trained(text)
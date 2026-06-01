from transformers import pipeline


MODEL_NAME = "MoritzLaurer/multilingual-MiniLMv2-L6-mnli-xnli"

_classifier = None


EVENT_LABELS = {
    "fire": "пожежа або загоряння",
    "traffic_accident": "дорожньо-транспортна пригода або аварія",
    "gas_leak": "витік газу або запах газу",
    "flood": "затоплення або підтоплення",
    "medical": "медична надзвичайна ситуація"
}


URGENCY_LABELS = {
    "LOW": "низька терміновість без небезпеки для життя",
    "MEDIUM": "середня терміновість потрібна перевірка",
    "HIGH": "висока терміновість є небезпека",
    "CRITICAL": "критична терміновість є постраждалі або загроза життю"
}


def get_classifier():
    global _classifier

    if _classifier is None:
        _classifier = pipeline(
            "zero-shot-classification",
            model=MODEL_NAME
        )

    return _classifier


def classify_by_labels(text: str, labels_dict: dict, hypothesis_template: str):
    classifier = get_classifier()

    candidate_labels = list(labels_dict.values())

    result = classifier(
        text,
        candidate_labels,
        hypothesis_template=hypothesis_template
    )

    best_label = result["labels"][0]
    best_score = float(result["scores"][0])

    for key, label_text in labels_dict.items():
        if label_text == best_label:
            return key, round(best_score, 2)

    return None, round(best_score, 2)


def predict_with_transformer(text: str):
    event_type, event_confidence = classify_by_labels(
        text,
        EVENT_LABELS,
        "Це повідомлення про {}."
    )

    urgency_level, urgency_confidence = classify_by_labels(
        text,
        URGENCY_LABELS,
        "Це повідомлення має {}."
    )

    if event_type is None:
        event_type = "unknown"

    if urgency_level is None:
        urgency_level = "LOW"

    confidence = (event_confidence + urgency_confidence) / 2

    return {
        "event_type": event_type,
        "urgency_level": urgency_level,
        "confidence": round(confidence, 2),
        "event_confidence": event_confidence,
        "urgency_confidence": urgency_confidence,
        "classifier_type": "zero_shot_xlm_roberta"
    }
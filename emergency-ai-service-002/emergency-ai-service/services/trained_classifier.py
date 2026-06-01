import torch
from transformers import AutoTokenizer, AutoModelForSequenceClassification


EVENT_MODEL_PATH = "models/event_classifier"
URGENCY_MODEL_PATH = "models/urgency_classifier"

_event_tokenizer = None
_event_model = None
_urgency_tokenizer = None
_urgency_model = None


def clear_trained_model_cache():
    global _event_tokenizer
    global _event_model
    global _urgency_tokenizer
    global _urgency_model

    _event_tokenizer = None
    _event_model = None
    _urgency_tokenizer = None
    _urgency_model = None


def get_device():
    return torch.device("cuda" if torch.cuda.is_available() else "cpu")


def get_event_model():
    global _event_tokenizer
    global _event_model

    if _event_tokenizer is None or _event_model is None:
        _event_tokenizer = AutoTokenizer.from_pretrained(EVENT_MODEL_PATH)
        _event_model = AutoModelForSequenceClassification.from_pretrained(EVENT_MODEL_PATH)
        _event_model.to(get_device())
        _event_model.eval()

    return _event_tokenizer, _event_model


def get_urgency_model():
    global _urgency_tokenizer
    global _urgency_model

    if _urgency_tokenizer is None or _urgency_model is None:
        _urgency_tokenizer = AutoTokenizer.from_pretrained(URGENCY_MODEL_PATH)
        _urgency_model = AutoModelForSequenceClassification.from_pretrained(URGENCY_MODEL_PATH)
        _urgency_model.to(get_device())
        _urgency_model.eval()

    return _urgency_tokenizer, _urgency_model


def predict_single(text: str, tokenizer, model):
    device = get_device()

    inputs = tokenizer(
        text,
        return_tensors="pt",
        truncation=True,
        padding=True,
        max_length=128
    )

    inputs = {key: value.to(device) for key, value in inputs.items()}

    with torch.no_grad():
        outputs = model(**inputs)
        probabilities = torch.softmax(outputs.logits, dim=-1)
        confidence, predicted_id = torch.max(probabilities, dim=-1)

    predicted_id = int(predicted_id.item())
    confidence = float(confidence.item())

    label = model.config.id2label[predicted_id]

    return label, round(confidence, 2)


def predict_with_trained_model(text: str):
    event_tokenizer, event_model = get_event_model()
    urgency_tokenizer, urgency_model = get_urgency_model()

    event_type, event_confidence = predict_single(text, event_tokenizer, event_model)
    urgency_level, urgency_confidence = predict_single(text, urgency_tokenizer, urgency_model)

    confidence = (event_confidence + urgency_confidence) / 2

    return {
        "event_type": event_type,
        "urgency_level": urgency_level,
        "confidence": round(confidence, 2),
        "event_confidence": event_confidence,
        "urgency_confidence": urgency_confidence,
        "classifier_type": "fine_tuned_xlm_roberta"
    }
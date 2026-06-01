import pandas as pd

from services.text_classifier import (
    analyze_text_zero_shot,
    analyze_text_trained
)


EVALUATION_DATASET_PATH = "data/evaluation_samples.csv"


def calculate_accuracy(correct: int, total: int):
    if total == 0:
        return 0

    return round(correct / total, 4)


def evaluate_model(mode: str):
    df = pd.read_csv(EVALUATION_DATASET_PATH)

    total = len(df)

    event_correct = 0
    urgency_correct = 0
    full_correct = 0
    address_detected = 0

    details = []

    for _, row in df.iterrows():
        text = row["text"]
        expected_event_type = row["event_type"]
        expected_urgency_level = row["urgency_level"]

        if mode == "zero-shot":
            result = analyze_text_zero_shot(text)
        elif mode == "trained":
            result = analyze_text_trained(text)
        else:
            raise ValueError("Невідомий режим оцінювання.")

        predicted_event_type = result["event_type"]
        predicted_urgency_level = result["urgency_level"]
        detected_address = result["detected_address"]

        is_event_correct = predicted_event_type == expected_event_type
        is_urgency_correct = predicted_urgency_level == expected_urgency_level
        is_full_correct = is_event_correct and is_urgency_correct

        if is_event_correct:
            event_correct += 1

        if is_urgency_correct:
            urgency_correct += 1

        if is_full_correct:
            full_correct += 1

        if detected_address:
            address_detected += 1

        details.append({
            "text": text,
            "detected_address": detected_address,
            "expected_event_type": expected_event_type,
            "predicted_event_type": predicted_event_type,
            "event_correct": is_event_correct,
            "expected_urgency_level": expected_urgency_level,
            "predicted_urgency_level": predicted_urgency_level,
            "urgency_correct": is_urgency_correct,
            "full_correct": is_full_correct,
            "confidence": result["confidence"],
            "classifier_type": result["classifier_type"]
        })

    return {
        "mode": mode,
        "total_samples": total,
        "event_type_accuracy": calculate_accuracy(event_correct, total),
        "urgency_level_accuracy": calculate_accuracy(urgency_correct, total),
        "overall_accuracy": calculate_accuracy(full_correct, total),
        "address_detection_rate": calculate_accuracy(address_detected, total),
        "event_correct": event_correct,
        "urgency_correct": urgency_correct,
        "full_correct": full_correct,
        "address_detected": address_detected,
        "details": details
    }


def evaluate_all_models():
    return {
        "zero_shot": evaluate_model("zero-shot"),
        "trained": evaluate_model("trained")
    }
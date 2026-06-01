from pathlib import Path
import shutil

import pandas as pd
from datasets import Dataset
from transformers import (
    AutoTokenizer,
    AutoModelForSequenceClassification,
    TrainingArguments,
    Trainer
)


BASE_MODEL = "xlm-roberta-base"

BASE_DATASET_PATH = "data/emergency_dataset.csv"
REAL_DATASET_PATH = "data/real_training_samples.csv"

EVENT_MODEL_DIR = "models/event_classifier"
URGENCY_MODEL_DIR = "models/urgency_classifier"

TEMP_EVENT_MODEL_DIR = "models/_event_classifier_new"
TEMP_URGENCY_MODEL_DIR = "models/_urgency_classifier_new"


EVENT_LABELS = {
    "fire": 0,
    "traffic_accident": 1,
    "gas_leak": 2,
    "flood": 3,
    "medical": 4
}

URGENCY_LABELS = {
    "LOW": 0,
    "MEDIUM": 1,
    "HIGH": 2,
    "CRITICAL": 3
}


def load_combined_dataset():
    base_df = pd.read_csv(BASE_DATASET_PATH)

    if Path(REAL_DATASET_PATH).exists():
        real_df = pd.read_csv(REAL_DATASET_PATH)
        df = pd.concat([base_df, real_df], ignore_index=True)
    else:
        df = base_df

    df = df.dropna(subset=["text", "event_type", "urgency_level"])
    df = df.drop_duplicates(subset=["text", "event_type", "urgency_level"])

    return df


def prepare_dataset(label_column: str, label_map: dict):
    df = load_combined_dataset()

    df["label"] = df[label_column].map(label_map)

    if df["label"].isna().any():
        unknown_values = df[df["label"].isna()][label_column].unique()
        raise ValueError(f"Невідомі класи у колонці {label_column}: {unknown_values}")

    df["label"] = df["label"].astype(int)

    dataset = Dataset.from_pandas(df[["text", "label"]])
    dataset = dataset.train_test_split(test_size=0.2, seed=42)

    tokenizer = AutoTokenizer.from_pretrained(BASE_MODEL)

    def tokenize(batch):
        return tokenizer(
            batch["text"],
            padding="max_length",
            truncation=True,
            max_length=128
        )

    tokenized_dataset = dataset.map(tokenize, batched=True)
    tokenized_dataset = tokenized_dataset.remove_columns(["text"])
    tokenized_dataset.set_format("torch")

    return tokenized_dataset, tokenizer


def train_classifier(label_column: str, label_map: dict, output_dir: str):
    tokenized_dataset, tokenizer = prepare_dataset(label_column, label_map)

    id2label = {value: key for key, value in label_map.items()}
    label2id = label_map

    model = AutoModelForSequenceClassification.from_pretrained(
        BASE_MODEL,
        num_labels=len(label_map),
        id2label=id2label,
        label2id=label2id
    )

    training_args = TrainingArguments(
        output_dir=output_dir,
        eval_strategy="epoch",
        save_strategy="epoch",
        learning_rate=2e-5,
        per_device_train_batch_size=4,
        per_device_eval_batch_size=4,
        num_train_epochs=3,
        weight_decay=0.01,
        logging_steps=50,
        save_total_limit=1,
        load_best_model_at_end=True
    )

    trainer = Trainer(
        model=model,
        args=training_args,
        train_dataset=tokenized_dataset["train"],
        eval_dataset=tokenized_dataset["test"]
    )

    trainer.train()

    Path(output_dir).mkdir(parents=True, exist_ok=True)

    trainer.save_model(output_dir)
    tokenizer.save_pretrained(output_dir)


def replace_model(temp_dir: str, target_dir: str):
    temp_path = Path(temp_dir)
    target_path = Path(target_dir)

    if not temp_path.exists():
        raise RuntimeError(f"Тимчасова модель не знайдена: {temp_dir}")

    if target_path.exists():
        shutil.rmtree(target_path)

    shutil.move(str(temp_path), str(target_path))


def train_all_models():
    if Path(TEMP_EVENT_MODEL_DIR).exists():
        shutil.rmtree(TEMP_EVENT_MODEL_DIR)

    if Path(TEMP_URGENCY_MODEL_DIR).exists():
        shutil.rmtree(TEMP_URGENCY_MODEL_DIR)

    print("Training event classifier...")
    train_classifier(
        label_column="event_type",
        label_map=EVENT_LABELS,
        output_dir=TEMP_EVENT_MODEL_DIR
    )

    print("Training urgency classifier...")
    train_classifier(
        label_column="urgency_level",
        label_map=URGENCY_LABELS,
        output_dir=TEMP_URGENCY_MODEL_DIR
    )

    replace_model(TEMP_EVENT_MODEL_DIR, EVENT_MODEL_DIR)
    replace_model(TEMP_URGENCY_MODEL_DIR, URGENCY_MODEL_DIR)

    print("Training finished. Models updated.")


if __name__ == "__main__":
    train_all_models()
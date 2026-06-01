import os
import uuid
import whisper
from fastapi import UploadFile


UPLOAD_DIR = "uploads/audio"
os.makedirs(UPLOAD_DIR, exist_ok=True)

_model = None


def get_model():
    global _model

    if _model is None:
        _model = whisper.load_model("base")

    return _model


async def transcribe_audio(file: UploadFile) -> str:
    if not file.filename:
        return ""

    extension = os.path.splitext(file.filename)[1].lower()

    if extension not in [".mp3", ".wav", ".m4a", ".ogg", ".webm"]:
        raise ValueError("Непідтримуваний формат аудіофайлу.")

    file_name = f"{uuid.uuid4()}{extension}"
    file_path = os.path.join(UPLOAD_DIR, file_name)

    content = await file.read()

    with open(file_path, "wb") as audio_file:
        audio_file.write(content)

    model = get_model()

    result = model.transcribe(
        file_path,
        language="uk",
        fp16=False
    )

    transcript = result.get("text", "").strip()

    return transcript
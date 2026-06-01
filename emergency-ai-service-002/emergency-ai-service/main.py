from fastapi import FastAPI, UploadFile, File, HTTPException
from fastapi.middleware.cors import CORSMiddleware

from schemas.analysis_schemas import (
    TextAnalyzeRequest,
    AnalyzeResult,
    TrainingSampleRequest,
    SettingsDto
)
from services.text_classifier import (
    analyze_text,
    analyze_text_zero_shot,
    analyze_text_trained
)
from services.speech_service import transcribe_audio
from services.training_service import (
    append_training_sample,
    get_training_samples_info,
    get_training_status,
    start_training
)
from services.settings_service import (
    get_settings,
    update_settings
)
from services.evaluation_service import (
    evaluate_model,
    evaluate_all_models
)
from data.sample_rules import EVENT_TYPES, URGENCY_LEVELS


app = FastAPI(
    title="Emergency AI Service",
    description="AI-модуль для розпізнавання мовлення та класифікації повідомлень про надзвичайні ситуації",
    version="1.0.0"
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


@app.get("/health")
def health():
    return {
        "status": "ok",
        "service": "Emergency AI Service"
    }


@app.get("/classes")
def get_classes():
    return {
        "event_types": EVENT_TYPES,
        "urgency_levels": URGENCY_LEVELS
    }


@app.get("/settings")
def settings():
    return get_settings()


@app.put("/settings")
def save_settings(request: SettingsDto):
    try:
        return update_settings(request.model_dump())

    except ValueError as ex:
        raise HTTPException(
            status_code=400,
            detail=str(ex)
        )


@app.get("/training-samples-info")
def training_samples_info():
    return get_training_samples_info()


@app.get("/training-status")
def training_status():
    return get_training_status()


@app.post("/training-samples")
def add_training_sample(request: TrainingSampleRequest):
    settings = get_settings()

    if not settings["training_api_enabled"]:
        raise HTTPException(
            status_code=403,
            detail="API додавання реальних прикладів вимкнено в налаштуваннях."
        )

    try:
        append_training_sample(
            text=request.text,
            event_type=request.event_type,
            urgency_level=request.urgency_level
        )

        return {
            "success": True,
            "message": "Реальний приклад додано."
        }

    except ValueError as ex:
        raise HTTPException(
            status_code=400,
            detail=str(ex)
        )


@app.post("/train")
def train_models_endpoint():
    settings = get_settings()

    if not settings["training_api_enabled"]:
        raise HTTPException(
            status_code=403,
            detail="API навчання вимкнено в налаштуваннях."
        )

    return start_training()


@app.post("/evaluate-zero-shot")
def evaluate_zero_shot():
    return evaluate_model("zero-shot")


@app.post("/evaluate-trained")
def evaluate_trained():
    return evaluate_model("trained")


@app.post("/evaluate-all")
def evaluate_all():
    return evaluate_all_models()


def build_warning(result: dict):
    settings = get_settings()
    threshold = settings["confidence_warning_threshold"]

    if result["event_type"] == "unknown":
        return "Тип події визначено невпевнено. Потрібна перевірка оператором."

    if result["confidence"] < threshold:
        return "Рівень впевненості низький. Результат потребує перевірки оператором."

    return None


def build_api_response(result: dict):
    return {
        "transcript": result["transcript"],
        "event_type": result["event_type"],
        "event_type_uk": result["event_type_uk"],
        "urgency_level": result["urgency_level"],
        "confidence": result["confidence"],
        "detected_address": result["detected_address"],
        "urgency_reasons": result["urgency_reasons"],
        "classifier_type": result["classifier_type"],
        "warning": build_warning(result)
    }


async def transcribe_uploaded_audio(file: UploadFile):
    if not file.filename:
        raise HTTPException(status_code=400, detail="Аудіофайл не передано.")

    try:
        transcript = await transcribe_audio(file)

    except ValueError as ex:
        raise HTTPException(status_code=400, detail=str(ex))

    except Exception:
        raise HTTPException(status_code=500, detail="Помилка під час розпізнавання аудіо.")

    if not transcript:
        raise HTTPException(status_code=400, detail="Не вдалося розпізнати текст з аудіофайлу.")

    return transcript


@app.post("/analyze-text", response_model=AnalyzeResult)
def analyze_text_endpoint(request: TextAnalyzeRequest):
    if not request.text or not request.text.strip():
        raise HTTPException(status_code=400, detail="Текст повідомлення не може бути порожнім.")

    return build_api_response(analyze_text(request.text))


@app.post("/analyze-text-zero-shot", response_model=AnalyzeResult)
def analyze_text_zero_shot_endpoint(request: TextAnalyzeRequest):
    if not request.text or not request.text.strip():
        raise HTTPException(status_code=400, detail="Текст повідомлення не може бути порожнім.")

    return build_api_response(analyze_text_zero_shot(request.text))


@app.post("/analyze-text-trained", response_model=AnalyzeResult)
def analyze_text_trained_endpoint(request: TextAnalyzeRequest):
    if not request.text or not request.text.strip():
        raise HTTPException(status_code=400, detail="Текст повідомлення не може бути порожнім.")

    return build_api_response(analyze_text_trained(request.text))


@app.post("/analyze-call", response_model=AnalyzeResult)
async def analyze_call_endpoint(file: UploadFile = File(...)):
    transcript = await transcribe_uploaded_audio(file)
    return build_api_response(analyze_text(transcript))


@app.post("/analyze-call-zero-shot", response_model=AnalyzeResult)
async def analyze_call_zero_shot_endpoint(file: UploadFile = File(...)):
    transcript = await transcribe_uploaded_audio(file)
    return build_api_response(analyze_text_zero_shot(transcript))


@app.post("/analyze-call-trained", response_model=AnalyzeResult)
async def analyze_call_trained_endpoint(file: UploadFile = File(...)):
    transcript = await transcribe_uploaded_audio(file)
    return build_api_response(analyze_text_trained(transcript))
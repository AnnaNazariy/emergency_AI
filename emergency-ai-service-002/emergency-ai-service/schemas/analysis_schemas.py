from pydantic import BaseModel
from typing import List, Optional


class TextAnalyzeRequest(BaseModel):
    text: str


class AnalyzeResult(BaseModel):
    transcript: str
    event_type: str
    event_type_uk: str
    urgency_level: str
    confidence: float
    detected_address: Optional[str] = None
    urgency_reasons: List[str] = []
    classifier_type: str
    warning: Optional[str] = None


class TrainingSampleRequest(BaseModel):
    text: str
    event_type: str
    urgency_level: str


class SettingsDto(BaseModel):
    default_classifier_mode: str
    confidence_warning_threshold: float
    address_extraction_enabled: bool
    training_api_enabled: bool
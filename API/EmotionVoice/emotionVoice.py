from transformers import pipeline, AutoModelForAudioClassification, AutoTokenizer
import torch
modelName="firdhokk/speech-emotion-recognition-with-openai-whisper-large-v3"
model = AutoModelForAudioClassification.from_pretrained(
    modelName
)

pipe = pipeline("audio-classification", model=modelName,device=0,top_k=model.config.num_labels)
print("Dispositivo del pipeline:", pipe.device)
print("Dispositivo del modelo:", next(model.parameters()).device)
print(model.config.num_labels)
print(model.config.id2label)
def get_emotions_from_audio_filename(filename:str):
    response=pipe(filename,top_k=model.config.num_labels)
    prediction={}
    for emotion in response:
        key=emotion["label"].lower()
        prediction[key]=emotion["score"]
    return prediction


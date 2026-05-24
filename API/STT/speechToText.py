from transformers import pipeline

spanish_trans_pipeline = pipeline("automatic-speech-recognition", model="openai/whisper-tiny")

def getTranscription(filename):
    res=spanish_trans_pipeline(filename,generate_kwargs={
        "task": "transcribe",
        "language": "spanish"
    })
    print(res)
    return res
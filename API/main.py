from fastapi import FastAPI, Request,status,UploadFile,Response, File, Form, BackgroundTasks
from fastapi.responses import FileResponse
import os
from pydantic import BaseModel
from EmotionVoice import emotionVoice
from LLM import llmModule
import asyncio
from STT import speechToText
from typing import Optional
import json
from TTS import textToSpeech
import base64
import subprocess
from pathlib import Path

app=FastAPI()


@app.get("/",status_code=status.HTTP_200_OK)
async def root():
    return {"message":"api esta viva"}

#uvicorn main:app --host 0.0.0.0 --port 8000
#pip install torch torchvision torchaudio --index-url https://download.pytorch.org/whl/cu118


@app.post("/emotions")
async def voice_emotions(file:UploadFile,response:Response,request:Request):
    input_path = os.path.join("./", file.filename)
    contents = await file.read()
    with open(input_path, "wb") as f:
        f.write(contents)
    predictions=emotionVoice.get_emotions_from_audio_filename(str(input_path))
    print(predictions)
    
class emotionsModel(BaseModel):
    anger: float
    fear: float
    sadness: float
    joy: float
    surprise: float
    neutral: float
    
class NPCInfo(BaseModel):
    rol:str
    conversation:list[str]
    emotion:Optional[str]
    gender:str
@app.post("/rol")
async def roltry(data:NPCInfo, response:Response, request:Request):
    print(data)
    respon=await llmModule.llmrequest(data.model_dump())

@app.post("/npc")
async def npc_pipeline(background_tasks:BackgroundTasks,file: UploadFile = File(...), rolInput: str = Form(...), conversationInput: str = Form(...),genderInput:str=Form(...), response: Response = None, request: Request = None):
    input_path = os.path.join("./", file.filename)
    contents = await file.read()
    with open(input_path, "wb") as f:
        f.write(contents)
    predictions = emotionVoice.get_emotions_from_audio_filename(str(input_path))
    # ================= PARSE CONVERSATION =================
    conversation_list = json.loads(conversationInput)
    last_message=speechToText.getTranscription(str(input_path))
    conversation_list.append(last_message["text"])
    # ================= BUILD NPC =================
    npc = NPCInfo(
        rol=rolInput,
        conversation=conversation_list,
        emotion=max(predictions,key=predictions.get),
        gender=genderInput
    )
    npc_dict = npc.model_dump()
    # ================= LLM =================
    llm_response = await llmModule.llmrequest(npc_dict)
    llm_response_dict=json.loads(llm_response)
    output_path="response.wav"
    emotion_voice=max(llm_response_dict["emotion"],key=llm_response_dict["emotion"].get)
# Ruta absoluta de la carpeta B
    carpeta_B = Path("INTRODUCIR RUTA ABSOLUTA A CARPETA B")
# Ruta de su entorno virtual
    venv_B = carpeta_B / ".venv/bin/python"  #ADAPTAR SI NO ES ESTA Linux
# Llamamos al main.py de la carpeta B con el argumento de destino (carpeta A)
    subprocess.run([str(venv_B), str(carpeta_B / "main.py"), str(Path(__file__).parent),str(llm_response_dict["msg"]),str(npc.gender),str(emotion_voice),str(output_path)])#CAMBIAR NOMBRE DEL ARCHIVO A EJECUTAR SI NO ES main.py
    # wav= textToSpeech.generateAudioFile(llm_response_dict["msg"],output_path)
        # ========= BORRADO DIFERIDO =========
    background_tasks.add_task(os.remove, input_path)
    background_tasks.add_task(os.remove, output_path)
    encoded_text = base64.b64encode(
    llm_response_dict["msg"].encode("utf-8")
    ).decode("ascii")
    encoded_user = base64.b64encode(
    last_message["text"].encode("utf-8")
    ).decode("ascii")
    encoded_emotion = base64.b64encode(
        json.dumps(llm_response_dict["emotion"]).encode("utf-8")
    ).decode("ascii")
    return FileResponse(
        path=output_path,
        media_type="audio/wav",
        filename="npc_response.wav",
        headers={
            "X-NPC-Text": encoded_text,
            "X-NPC-Emotion": encoded_emotion,
            "X-User-Text": encoded_user,
        }
    )
    
    
    
    

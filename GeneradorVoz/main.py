import torch
from parler_tts import ParlerTTSForConditionalGeneration
from transformers import AutoTokenizer
import soundfile as sf
def generateDesc(gender,emotion):
    speaker="Olivia"
    if gender=="male":
        speaker="Steven"
    description_emotion_based={
        "anger":"delivers a slighty expressive and angry speech with a high speed and pitch.",
        "sadness":"delivers a slighty expressive and sad speech with a low speed and pitch.",
        "joy":"delivers a slighty expressive and happy speech with a high speed and pitch.",
        "neutral":"delivers an unexpressive speech with a low speed and pitch.",
        "fear":"delivers a slighty expressive and feared speech with a high speed and pitch.",
        "surprised":"delivers a slighty expressive and surprised speech with a high speed and pitch."}
    
    description = f"{speaker} {description_emotion_based[emotion]} The recording is of very high quality, with the speaker's voice sounding clear and very close up."
    print(description)
    return description
def generateAudio(prompt,gender,filename,emotion):
    device = "cuda:0" if torch.cuda.is_available() else "cpu"
    print(device)
    model = ParlerTTSForConditionalGeneration.from_pretrained("parler-tts/parler-tts-mini-multilingual-v1.1").to(device)
    tokenizer = AutoTokenizer.from_pretrained("parler-tts/parler-tts-mini-multilingual-v1.1")
    description_tokenizer = AutoTokenizer.from_pretrained(model.config.text_encoder._name_or_path)
    description=generateDesc(gender,emotion)
    #Steven Olivia
    input_ids = description_tokenizer(description, return_tensors="pt").input_ids.to(device)
    prompt_input_ids = tokenizer(prompt, return_tensors="pt").input_ids.to(device)

    generation = model.generate(input_ids=input_ids, prompt_input_ids=prompt_input_ids)
    audio_arr = generation.cpu().numpy().squeeze()
    sf.write(filename, audio_arr, model.config.sampling_rate)


import sys
import shutil
from pathlib import Path

def mover_archivo_a_carpeta_A(ruta_carpeta_a,filename):
    """
    Mueve prueba.wav de la carpeta B a la carpeta A
    """
    archivo_origen = Path(__file__).parent / filename
    archivo_destino = Path(ruta_carpeta_a) / filename

    if not archivo_origen.exists():
        print(f"Error: {archivo_origen} no existe.")
        return

    # Mueve el archivo
    shutil.move(str(archivo_origen), str(archivo_destino))
    print(f"Archivo movido a {archivo_destino}")

if __name__ == "__main__":
    print(sys.argv)
    if len(sys.argv) != 6:
        print("Uso: python main.py <ruta_carpeta_destino>")
        sys.exit(1)

    carpeta_destino = sys.argv[1]
    prompt=sys.argv[2]
    gender=sys.argv[3]
    emotion=sys.argv[4]
    filename=sys.argv[5]
    generateAudio(prompt,gender,filename,emotion)
    mover_archivo_a_carpeta_A(carpeta_destino,filename,emotion)
    
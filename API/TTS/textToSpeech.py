from supertonic import TTS

def generateAudioFile(text,path):
    tts = TTS(auto_download=True)

    style = tts.get_voice_style(voice_name="M1")
    wav, duration = tts.synthesize(text, voice_style=style,lang="es")

    tts.save_audio(wav, path)
    return wav

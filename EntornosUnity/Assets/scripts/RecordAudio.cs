using UnityEngine;
using System.IO;
using System;
using TMPro;


public class RecordAudio : MonoBehaviour
{

    private string micDevice;
    private bool isRecording = false;
    private AudioClip audioClip = null;
    [SerializeField] private TMP_Text controlText;

    [SerializeField] private int maxRecordingSeconds = 30;
    [SerializeField] private int sampleRate = 16000; // Ideal para Whisper
/// <summary>
/// Obtiene el micrófono
/// </summary>
    void Start()
    {

        if (Microphone.devices.Length > 0)
        {
            micDevice = Microphone.devices[0];
            Debug.Log("Micrófono detectado: " + micDevice);
        }
        else
        {
            Debug.LogError("No se detectó ningún micrófono.");
        }
    }
/// <summary>
/// Pasa de grabar a dejar de grabar
/// </summary>
    public void ToggleRecording()
    {
        if (!isRecording)
            StartRecording();
        else
            StopRecordingAndGetWav();
    }
/// <summary>
/// Empieza a grabar
/// </summary>
    public void StartRecording()
    {
        if (micDevice == null || isRecording) return;

        audioClip = Microphone.Start(micDevice, false, maxRecordingSeconds, sampleRate);
        isRecording = true;
        Debug.Log("Grabando...");
        controlText.text="Grabando...";
    }

    /// <summary>
    /// Detiene la grabación y devuelve el audio en formato WAV (byte[])
    /// </summary>
    public byte[] StopRecordingAndGetWav()
    {
        if (!isRecording) return null;

        int position = Microphone.GetPosition(micDevice);
        Microphone.End(micDevice);
        isRecording = false;

        if (position <= 0)
        {
            Debug.LogWarning("No se grabó audio.");
            return null;
        }

        Debug.Log("Grabación terminada. Samples: " + position);

        // Recortar al tamaño real grabado
        float[] samples = new float[position * audioClip.channels];
        audioClip.GetData(samples, 0);

        AudioClip trimmedClip = AudioClip.Create(
            "TrimmedAudio",
            position,
            audioClip.channels,
            audioClip.frequency,
            false
        );

        trimmedClip.SetData(samples, 0);

        return AudioClipToWav(trimmedClip);

    }
/// <summary>
/// 
/// </summary>
/// <param name="clip"></param>
/// <returns></returns>
    private byte[] AudioClipToWav(AudioClip clip)
    {
        if (clip == null) return null;

        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        return ConvertToWav(samples, clip.channels, clip.frequency);
    }
/// <summary>
/// Función que convierte a wav  el audio clip
/// </summary>
/// <param name="samples"></param>
/// <param name="channels"></param>
/// <param name="sampleRate"></param>
/// <returns></returns>
    private byte[] ConvertToWav(float[] samples, int channels, int sampleRate)
    {
        using (MemoryStream stream = new MemoryStream())
        {
            stream.Write(System.Text.Encoding.UTF8.GetBytes("RIFF"), 0, 4);
            stream.Write(BitConverter.GetBytes(0), 0, 4); // placeholder
            stream.Write(System.Text.Encoding.UTF8.GetBytes("WAVE"), 0, 4);

            stream.Write(System.Text.Encoding.UTF8.GetBytes("fmt "), 0, 4);
            stream.Write(BitConverter.GetBytes(16), 0, 4);
            stream.Write(BitConverter.GetBytes((ushort)1), 0, 2); // PCM
            stream.Write(BitConverter.GetBytes((ushort)channels), 0, 2);
            stream.Write(BitConverter.GetBytes(sampleRate), 0, 4);
            stream.Write(BitConverter.GetBytes(sampleRate * channels * 2), 0, 4);
            stream.Write(BitConverter.GetBytes((ushort)(channels * 2)), 0, 2);
            stream.Write(BitConverter.GetBytes((ushort)16), 0, 2);

            stream.Write(System.Text.Encoding.UTF8.GetBytes("data"), 0, 4);
            stream.Write(BitConverter.GetBytes(samples.Length * 2), 0, 4);

            foreach (var sample in samples)
            {
                short intData = (short)Mathf.Clamp(sample * short.MaxValue, short.MinValue, short.MaxValue);
                byte[] bytesData = BitConverter.GetBytes(intData);
                stream.Write(bytesData, 0, bytesData.Length);
            }
            stream.Seek(4, SeekOrigin.Begin);
            stream.Write(BitConverter.GetBytes((int)(stream.Length - 8)), 0, 4);

            return stream.ToArray();
        }
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using System;
using Newtonsoft.Json;
using TMPro;
using UnityEngine.SceneManagement;

public class APIRequest : MonoBehaviour
{
    [SerializeField] private string apiUrl = "http://192.168.1.55:8000/npc"; // IP del otro PC
    [SerializeField] private NPCController nPC;
    [SerializeField] private TMP_Text controlText;

 void Start()
    {

    }
    /// <summary>
    /// Empieza la corrutina que realiza la petición y establece el texto del feedback en procesando información
    /// </summary>
    /// <param name="audioBytes"></param>
    /// <param name="roleInput"></param>
    /// <param name="conversationInput"></param>
    /// <param name="genderInput"></param>
    /// <param name="audioSource"></param>
    public void SendRequest(byte[] audioBytes, string roleInput, string conversationInput,string genderInput, AudioSource audioSource)
    {
        controlText.text="Procesando informacion";
        StartCoroutine(PostRequest(audioBytes, roleInput, conversationInput,genderInput,audioSource));
    }
    /// <summary>
    /// Petición post rellena formulario y gestiona la respuesta
    /// </summary>
    /// <param name="audioData"></param>
    /// <param name="roleInput"></param>
    /// <param name="conversationInput"></param>
    /// <param name="genderInput"></param>
    /// <param name="audioSource"></param>
    /// <returns></returns>
    private IEnumerator PostRequest(byte[] audioData, string roleInput, string conversationInput,string genderInput,AudioSource audioSource)
    {
        WWWForm form = new WWWForm();

        form.AddBinaryData("file", audioData, "audio.wav", "audio/wav");
        form.AddField("rolInput", roleInput);
        form.AddField("conversationInput", conversationInput);
        form.AddField("genderInput",genderInput);
        UnityWebRequest request = UnityWebRequest.Post(apiUrl, form);
        request.downloadHandler = new DownloadHandlerAudioClip(apiUrl, AudioType.WAV);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }

        // 📌 Leer headers personalizados
        string emotionHeader = request.GetResponseHeader("X-NPC-Emotion");
        string npcNameHeader = request.GetResponseHeader("X-NPC-Text");
        string userHeader = request.GetResponseHeader("X-User-Text");
        byte[] decodedTextBytes = Convert.FromBase64String (npcNameHeader);
        string decodedText = Encoding.UTF8.GetString (decodedTextBytes);
        byte[] decodedEmotionBytes = Convert.FromBase64String (emotionHeader);
        string decodedEmotion = Encoding.UTF8.GetString (decodedEmotionBytes);
        byte[] decodedUserBytes = Convert.FromBase64String (userHeader);
        string decodedUser = Encoding.UTF8.GetString (decodedUserBytes);
        EmotionData emotions = JsonConvert.DeserializeObject<EmotionData>(decodedEmotion);
        Debug.Log("Emotion: " + decodedEmotion);
        Debug.Log("NPC emotion: " + decodedText);
        Debug.Log("User: " + decodedUser);
        Debug.Log("anger: "+emotions.anger);
        nPC.SetFace(emotions);
        nPC.AddConversationLine(decodedUser);
        nPC.AddConversationLine(decodedText);
        AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
        audioSource.clip = clip;
        audioSource.Play();
        controlText.text="Manten R para grabar tu voz";

        if(emotions.postiveOverNegative()){
        Debug.Log("Fin");
            SceneManager.LoadScene("EndScene");

        } 
    }
}

[System.Serializable]
public class EmotionData
{
    public float joy;
    public float fear;
    public float anger;
    public float sadness;
    public float neutral;
    public float disgust;
    public float surprise;
    public bool postiveOverNegative()
    {
        return (joy+neutral)>(anger+sadness+disgust+fear);
    }
}

using UnityEngine;
using UniVRM10;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Mail;
public class NPCController : MonoBehaviour
{
    public NPCData data;
    public APIRequest apiClient;
    public SkinnedMeshRenderer faceRenderer;
    private string baseConversation;
    // Para guardar tus valores de emociones
    private float joyValue = 0f;
    private float angryValue = 0f;
        private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    /// <summary>
    /// Reproduce el audio inicial y guarda el inicio de la conversación para resetearlo al cerrar el juego
    /// </summary>
    private void Start()
    {
                audioSource = GetComponent<AudioSource>();
        baseConversation=data.baseConversation;
        Debug.Log(baseConversation);
        if (audioSource != null)
        {
            audioSource.loop = false;   // Asegura que no se repita
            audioSource.Play();         // Reproduce una sola vez
        }
        else
        {
            Debug.LogWarning("No se encontró un AudioSource en este objeto.");
        }
    }
    public void Talk(byte[] audioBytes)
    {

        apiClient.SendRequest(
            audioBytes,
            data.rolePrompt,
            data.baseConversation,
            data.gender,
            audioSource
        );
    }
    /// <summary>
    /// Establece la cara del NPC se quita el VRM Controller aunque salga error en la consola para simplificar y agilizar las
    /// </summary>
    /// <param name="emotions"></param>
    public void SetFace(EmotionData emotions)
    {
        //fear: surprise*0.7+Sorrow*0.2+Angry *0.1 
        //disgust:angry*0.8+fun*0.15+Sorrow*0.05
        float angerValue=emotions.anger+ emotions.disgust*0.8f+emotions.fear*0.1f;
        float sadnessValue=emotions.sadness+ emotions.disgust*0.05f;

        faceRenderer.SetBlendShapeWeight(faceRenderer.sharedMesh.GetBlendShapeIndex("Fcl_ALL_Joy"), emotions.joy*100);
        faceRenderer.SetBlendShapeWeight(faceRenderer.sharedMesh.GetBlendShapeIndex("Fcl_ALL_Neutral"), emotions.neutral*100);
        faceRenderer.SetBlendShapeWeight(faceRenderer.sharedMesh.GetBlendShapeIndex("Fcl_ALL_Sorrow"),sadnessValue*100);
        faceRenderer.SetBlendShapeWeight(faceRenderer.sharedMesh.GetBlendShapeIndex("Fcl_ALL_Angry"), angerValue*100);
        faceRenderer.SetBlendShapeWeight(faceRenderer.sharedMesh.GetBlendShapeIndex("Fcl_ALL_Surprised"), emotions.surprise*100);
        faceRenderer.SetBlendShapeWeight(faceRenderer.sharedMesh.GetBlendShapeIndex("Fcl_ALL_Fun"), emotions.disgust*0.15f*100);

    }

/// <summary>
/// Añade la frase a la conversación
/// </summary>
/// <param name="newLine"></param>
public void AddConversationLine(string newLine)
{

    List<string> conversationList = new List<string>();

    if (!string.IsNullOrEmpty(data.baseConversation))
    {
        conversationList = JsonConvert.DeserializeObject<List<string>>(data.baseConversation);
    }

    conversationList.Add(newLine);

    data.baseConversation = JsonConvert.SerializeObject(conversationList);

    Debug.Log("Conversation updated: " + data.baseConversation);
}
/// <summary>
/// resetea la conversación
/// </summary>
private void OnDestroy() {
    data.baseConversation=baseConversation;
}
}

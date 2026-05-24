using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecordController : MonoBehaviour
{
    // Start is called before the first frame update
public RecordAudio recorder;
public NPCController npcController;

void Update()
{
    if (Input.GetKeyDown(KeyCode.R))
        {
            
        recorder.StartRecording();
        }

    if (Input.GetKeyUp(KeyCode.R))
    {
        byte[] wav = recorder.StopRecordingAndGetWav();
        if (wav != null)
            npcController.Talk(wav);
    }
}
}
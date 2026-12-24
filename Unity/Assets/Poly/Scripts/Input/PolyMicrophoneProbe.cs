using UnityEngine;
using ChatdollKit.SpeechListener;

[RequireComponent(typeof(MicrophoneManager))]
public class PolyMicrophoneProbe : MonoBehaviour
{
    private MicrophoneManager mic;
    private bool capturing;
    private SpeechListenerBase listener;

    private void Awake()
    {
        mic = GetComponent<MicrophoneManager>();
        mic.AutoStart = false;
        mic.MicrophoneProvider =
            new UnityMicrophoneProvider();
        listener = GetComponent<SpeechListenerBase>();
    }

    [ContextMenu("Start Microphone")]
    public void StartCapture()
    {
        if (!Application.isPlaying || capturing)
            return;

        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone detected.");
            return;
        }

        mic.StartMicrophone();

        if (listener is PolyWhisperSpeechListener whisper)
            whisper.BeginListening();
        else if (listener != null)
            listener.StartListening(); 
            
        capturing = true;
    }

    [ContextMenu("Stop Microphone")]
    public void StopCapture()
    {
        if (!capturing)
            return;

        if (listener is PolyWhisperSpeechListener whisper)
            whisper.EndListening();
        else if (listener != null)
            listener.StopListening();
    
        mic.StopMicrophone();
        capturing = false;
    }

    private void OnDisable()
    {
        StopCapture();
    }
}

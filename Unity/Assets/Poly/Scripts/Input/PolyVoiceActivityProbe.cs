using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;
using ChatdollKit.SpeechListener;

public class PolyVoiceActivityProbe : SpeechListenerBase
{
    [SerializeField] private bool voiceDetected;
    [SerializeField] private bool recordingUtterance;

    protected override void Update()
    {
        base.Update();

        voiceDetected = IsVoiceDetected;
        recordingUtterance = IsRecording;
    }

    protected override UniTask<string> ProcessTranscriptionAsync(
        float[] samples,
        int sampleRate,
        CancellationToken token)
    {
        float duration = (float)samples.Length / sampleRate;

        Debug.Log($"Utterance captured: {duration:F2}s");

        return UniTask.FromResult(string.Empty);
    }
}

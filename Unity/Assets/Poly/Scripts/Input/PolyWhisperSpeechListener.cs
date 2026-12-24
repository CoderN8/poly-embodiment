using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;
using ChatdollKit.SpeechListener;

public class PolyWhisperSpeechListener : SpeechListenerBase
{
    [Header("Whisper Settings")]
    [SerializeField] private string endpoint =
        "http://localhost:8001/v1/audio/transcriptions";

    [SerializeField] private string model =
        "Systran/faster-whisper-base.en";

    [SerializeField] private int timeoutSeconds = 30;

    [Header("Diagnostics")]
    [SerializeField] private bool voiceDetected;
    [SerializeField] private bool recordingUtterance;
    [SerializeField] private bool isTranscribing;
    public bool IsTranscribing => isTranscribing;

    private bool listeningRequested;
    private CancellationTokenSource pendingRequest;

    [Serializable]
    private class TranscriptionResponse
    {
        public string text;
    }

    public void BeginListening()
    {
        listeningRequested = true;
        StartListening();
    }

    public void EndListening()
    {
        listeningRequested = false;
        pendingRequest?.Cancel();
        StopListening();
    }

    protected override void Update()
    {
        if (!listeningRequested)
            StopListening();

        base.Update();

        voiceDetected = IsVoiceDetected;
        recordingUtterance = IsRecording;
    }

    protected override async UniTask<string> ProcessTranscriptionAsync(
        float[] samples,
        int sampleRate,
        CancellationToken token)
    {
        if (!listeningRequested || !isActiveAndEnabled)
            return string.Empty;

        if (samples.Length == 0 || pendingRequest != null)
            return string.Empty;

        using var cancellation =
            CancellationTokenSource.CreateLinkedTokenSource(
                token, this.GetCancellationTokenOnDestroy());

        pendingRequest = cancellation;
        isTranscribing = true;

        var timer = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var wav = SampleToPCM(samples, sampleRate, 1);

            var form = new WWWForm();
            form.AddField("model", model);
            form.AddField("language", "en");
            form.AddField("response_format", "json");
            form.AddBinaryData(
                "file", wav, "utterance.wav", "audio/wav");

            using var request =
                UnityWebRequest.Post(endpoint, form);

            request.timeout = timeoutSeconds;

            await request.SendWebRequest().ToUniTask(
                cancellationToken: cancellation.Token);

            cancellation.Token.ThrowIfCancellationRequested();

            var response =
                JsonUtility.FromJson<TranscriptionResponse>(
                    request.downloadHandler.text);

            Debug.Log(
                $"Whisper latency: {timer.Elapsed.TotalSeconds:F2}s");

            return response?.text?.Trim() ?? string.Empty;
        }
        finally
        {
            isTranscribing = false;
            pendingRequest = null;
        }
    }

    private void OnDisable()
    {
        EndListening();
    }
}
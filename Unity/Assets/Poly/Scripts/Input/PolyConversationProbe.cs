using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;
using ChatdollKit.Model;
using ChatdollKit.SpeechListener;

[RequireComponent(typeof(MicrophoneManager))]
[RequireComponent(typeof(PolyWhisperSpeechListener))]
public class PolyConversationProbe : MonoBehaviour
{
    [SerializeField] private SpeechController speech;
    [SerializeField] private PolyBehaviorController behavior;
    [SerializeField] private int cooldownMs = 350;

    private MicrophoneManager mic;
    private PolyWhisperSpeechListener listener;
    private CancellationTokenSource turn;

    private bool conversationActive;
    private bool microphoneOpen;

    private void Awake()
    {
        mic = GetComponent<MicrophoneManager>();
        listener = GetComponent<PolyWhisperSpeechListener>();

        mic.AutoStart = false;
        mic.MicrophoneProvider =
            new UnityMicrophoneProvider();
    }

    private void OnEnable()
    {
        listener.OnRecognized = RespondAsync;
    }

    private void Update()
    {
        if (!conversationActive || turn != null)
            return;

        var activity = listener.IsTranscribing
            ? PolyActivity.Thinking
            : PolyActivity.Listening;

        if (behavior.Activity != activity)
            behavior.SetActivity(activity);
    }

    [ContextMenu("Start Conversation")]
    public void StartConversation()
    {
        if (!Application.isPlaying ||
            conversationActive ||
            turn != null ||
            listener.IsTranscribing)
            return;

        if (Microphone.devices.Length == 0 ||
            behavior == null ||
            speech == null ||
            speech.AudioSource == null ||
            speech.SpeechSynthesizerFunc == null)
        {
            Debug.LogError("Conversation setup incomplete.");
            return;
        }

        conversationActive = true;
        OpenMicrophone();
        listener.BeginListening();

        behavior.SetActivity(PolyActivity.Listening);
    }

    [ContextMenu("Stop Conversation")]
    public void StopConversation()
    {
        if (!conversationActive && turn == null)
            return;

        conversationActive = false;

        listener.EndListening();
        CloseMicrophone();

        turn?.Cancel();
        speech.StopSpeech();
        behavior.SetActivity(PolyActivity.Idle);
    }

    private async UniTask RespondAsync(string text)
    {
        if (!conversationActive ||
            !isActiveAndEnabled ||
            string.IsNullOrWhiteSpace(text) ||
            turn != null)
            return;

        using var cancellation =
            CancellationTokenSource.CreateLinkedTokenSource(
                this.GetCancellationTokenOnDestroy());

        turn = cancellation;
        var token = cancellation.Token;

        CloseMicrophone();
        behavior.SetActivity(PolyActivity.Thinking);

        try
        {
            string reply = $"I heard you say: {text}";

            var clip = await speech.SpeechSynthesizerFunc(
                reply,
                new Dictionary<string, object>(),
                token);

            token.ThrowIfCancellationRequested();

            if (clip == null)
                throw new Exception("No audio received from TTS.");

            speech.AudioSource.PlayOneShot(clip);

            await UniTask.WaitWhile(
                () => speech.AudioSource.isPlaying,
                cancellationToken: token);

            await UniTask.Delay(
                cooldownMs,
                cancellationToken: token);
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Conversation turn canceled.");
        }
        catch (Exception ex)
        {
            Debug.LogError(ex.Message);
        }
        finally
        {
            if (speech != null)
                speech.StopSpeech();

            turn = null;

            if (conversationActive && isActiveAndEnabled)
            {
                OpenMicrophone();
                behavior.SetActivity(PolyActivity.Listening);
            }
        }
    }

    private void OpenMicrophone()
    {
        if (microphoneOpen)
            return;

        mic.StartMicrophone();
        microphoneOpen = true;
    }

    private void CloseMicrophone()
    {
        if (!microphoneOpen)
            return;

        mic.StopMicrophone();
        microphoneOpen = false;
    }

    private void OnDisable()
    {
        StopConversation();

        if (listener != null)
            listener.OnRecognized = null;
    }
}
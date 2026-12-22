using System.Collections.Generic;
using UnityEngine;
using ChatdollKit.Model;
using Cysharp.Threading.Tasks;
using ChatdollKit.SpeechSynthesizer;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(SpeechController))]
[RequireComponent(typeof(PolyBehaviorController))]
public class PolySpeechBridge : MonoBehaviour
{
    [SerializeField] private AudioClip testClip;
    [SerializeField] private SpeechSynthesizerBase speechProvider;

    [SerializeField, TextArea(2, 5)] private string testText =
    "Hello Nate! My voice is being generated locally.";

    private AudioSource audioSource;
    private SpeechController speech;
    private PolyBehaviorController behavior;

    private PolyActivity previousActivity;
    private bool wasSpeaking;
    private bool testRunning;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        speech = GetComponent<SpeechController>();
        behavior = GetComponent<PolyBehaviorController>();

        speech.AudioSource = audioSource;

        // Temporary local speech provider.
        if (speechProvider != null)
        {
            speech.SpeechSynthesizerFunc =
                speechProvider.GetAudioClipAsync;
        }
        else if (testClip != null)
        {
            speech.SpeechSynthesizerFunc =
                (text, parameters, token) =>
                    UniTask.FromResult(testClip);
        }
    }

    private void Update()
    {
        bool speaking = audioSource.isPlaying;

        if (speaking && !wasSpeaking)
        {
            previousActivity = behavior.Activity;
            behavior.SetActivity(PolyActivity.Speaking);
        }
        else if (!speaking && wasSpeaking)
        {
            if (behavior.Activity == PolyActivity.Speaking)
                behavior.SetActivity(previousActivity);
        }

        wasSpeaking = speaking;
    }

    [ContextMenu("Play Test Speech")]
    private void PlayTestSpeech()
    {
        if (Application.isPlaying &&
            (speechProvider != null || testClip != null)
            && !testRunning)
        {
            RunTest().Forget();
        }
    }

    private async UniTask RunTest()
    {
        testRunning = true;

        try
        {
            await speech.Say(
                new List<Voice>
                {
                    new Voice(
                        testText,
                        0f, 0f, null, false, null)
                },
                this.GetCancellationTokenOnDestroy());
        }
        finally
        {
            testRunning = false;
        }
    }

    [ContextMenu("Stop Speech")]
    private void StopSpeech()
    {
        if (Application.isPlaying)
            speech.StopSpeech();
    }
}
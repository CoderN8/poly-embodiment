using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using ChatdollKit.SpeechSynthesizer;

public class PolyKokoroSpeechSynthesizer
    : SpeechSynthesizerBase
{
    [SerializeField]
    private string endpoint =
        "http://localhost:8880/v1/audio/speech";

    [SerializeField] private string voice = "af_heart";
    [SerializeField] private float speed = 1f;

    public override bool IsEnabled
    {
        get => enabled;
        set => enabled = value;
    }

    protected override async UniTask<AudioClip>
        DownloadAudioClipAsync(
            string text,
            Dictionary<string, object> parameters,
            CancellationToken token)
    {
        var payload = new
        {
            model = "kokoro",
            input = text,
            voice = voice,
            response_format = "mp3",
            speed = speed
        };

        byte[] body = Encoding.UTF8.GetBytes(
            JsonConvert.SerializeObject(payload));

        using (var request =
            UnityWebRequestMultimedia.GetAudioClip(
                endpoint, AudioType.MPEG))
        {
            request.method = "POST";
            request.uploadHandler =
                new UploadHandlerRaw(body);

            request.SetRequestHeader(
                "Content-Type", "application/json");

            request.timeout = Timeout;

            try
            {
                await request.SendWebRequest()
                    .ToUniTask(cancellationToken: token);

                return DownloadHandlerAudioClip
                    .GetContent(request);
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    "Kokoro TTS failed: " + ex.Message);
                return null;
            }
        }
    }

    protected override string GetCacheKey(
        string text,
        Dictionary<string, object> parameters)
    {
        return $"{base.GetCacheKey(text, parameters)}"
            + $"|{endpoint}|{voice}|{speed}";
    }
}
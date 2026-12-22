using System.Collections;
using UnityEngine;
using UniVRM10;
using ChatdollKit.Model;
using Cysharp.Threading.Tasks;

public class PolyVrm10Blink : MonoBehaviour, IBlink
{
    [SerializeField] private float minInterval = 2f;
    [SerializeField] private float maxInterval = 6f;

    private Vrm10Instance avatar;
    private Coroutine blinkRoutine;

    public void Setup(GameObject avatarObject)
    {
        StopBlink();
        avatar = avatarObject.GetComponent<Vrm10Instance>();
    }

    public UniTask StartBlinkAsync()
    {
        if (avatar != null && blinkRoutine == null
            && isActiveAndEnabled)
        {
            blinkRoutine = StartCoroutine(BlinkLoop());
        }

        return UniTask.CompletedTask;
    }

    public void StopBlink()
    {
        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }

        SetBlink(0f);
    }

    private IEnumerator BlinkLoop()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(
                Random.Range(minInterval, maxInterval));

            yield return AnimateBlink(0f, 1f, 0.07f);
            yield return new WaitForSecondsRealtime(0.05f);
            yield return AnimateBlink(1f, 0f, 0.12f);
        }
    }

    private IEnumerator AnimateBlink(
        float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetBlink(Mathf.Lerp(from, to, elapsed / duration));
            yield return null;
        }

        SetBlink(to);
    }

    private void SetBlink(float weight)
    {
        if (avatar != null)
        {
            avatar.Runtime.Expression.SetWeight(
                ExpressionKey.CreateFromPreset(ExpressionPreset.blink),
                weight);
        }
    }

    private void OnDisable()
    {
        StopBlink();
    }
}
using System;
using UnityEngine;
using UniVRM10;
using ChatdollKit.Model;

public class PolyVrm10FaceProxy : MonoBehaviour, IFaceExpressionProxy
{
    [SerializeField] private float transitionSeconds = 0.25f;

    private Vrm10Instance avatar;
    private ExpressionPreset target = ExpressionPreset.neutral;
    private float targetWeight = 1f;

    private static readonly ExpressionPreset[] Presets =
    {
        ExpressionPreset.neutral,
        ExpressionPreset.happy,
        ExpressionPreset.sad,
        ExpressionPreset.angry,
        ExpressionPreset.relaxed,
        ExpressionPreset.surprised
    };

    public void Setup(GameObject avatarObject)
    {
        avatar = avatarObject.GetComponent<Vrm10Instance>();

        if (avatar == null)
            Debug.LogError("VRM 1.0 instance not found.");
    }

    public void SetExpression(string name = "Neutral", float value = 1f)
    {
        SelectExpression(name, value);
        ApplyExpressions(1f);
    }

    public void SetExpressionSmoothly(
        string name = "Neutral", float value = 1f)
    {
        SelectExpression(name, value);
    }

    private void SelectExpression(string name, float value)
    {
        if (!Enum.TryParse(name, true, out ExpressionPreset preset)
            || Array.IndexOf(Presets, preset) < 0)
        {
            Debug.LogWarning("Unsupported expression: " + name);
            return;
        }

        target = preset;
        targetWeight = Mathf.Clamp01(value);
    }

    private void Update()
    {
        ApplyExpressions(
            Time.deltaTime / Mathf.Max(transitionSeconds, 0.001f));
    }

    private void ApplyExpressions(float step)
    {
        if (avatar == null)
            return;

        var expressions = avatar.Runtime.Expression;

        foreach (var preset in Presets)
        {
            var key = ExpressionKey.CreateFromPreset(preset);
            float desired = preset == target ? targetWeight : 0f;

            expressions.SetWeight(key,
                Mathf.MoveTowards(
                    expressions.GetWeight(key), desired, step));
        }
    }
}
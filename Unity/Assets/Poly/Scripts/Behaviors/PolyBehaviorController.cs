using System;
using System.Collections.Generic;
using UnityEngine;
using ChatdollKit.Model;
using DollAnimation = ChatdollKit.Model.Animation;

public enum PolyActivity
{
    Idle,
    Listening,
    Thinking,
    Speaking,
    Working
}

public enum PolyReaction
{
    Wave = 2,
    Pout = 3,
    Brave = 4,
    Calm = 5,
    Concerned = 6,
    Energetic = 7,
    Pitiable = 8,
    Surprised = 9
}

[RequireComponent(typeof(ModelController))]
[RequireComponent(typeof(PolyGazeBehavior))]
public class PolyBehaviorController : MonoBehaviour
{
    [Header("Activity")]
    [SerializeField] private PolyActivity activity;
    public PolyActivity Activity => activity;

    [Header("Diagnostic Controls")]
    [SerializeField] private PolyReaction testReaction;
    [SerializeField] private float testDuration = 3f;
    [SerializeField] private bool applyDefaultFace = true;

    private ModelController model;
    private PolyGazeBehavior gaze;
    private PolyActivity? appliedActivity;
    private float reactionEndsAt;

    private void Awake()
    {
        model = GetComponent<ModelController>();
        gaze = GetComponent<PolyGazeBehavior>();

        RegisterIdle("normal", 0, 8f, 3);
        RegisterIdle("normal", 1, 5f, 1);

        RegisterIdle("idle", 0, 8f, 3);
        RegisterIdle("idle", 1, 5f, 1);
        RegisterIdle("listening", 0, 8f);
        RegisterIdle("thinking", 1, 5f);
        RegisterIdle("speaking", 0, 8f);
        RegisterIdle("working", 1, 8f);

        foreach (PolyReaction reaction in
            Enum.GetValues(typeof(PolyReaction)))
        {
            model.RegisterAnimation(
                reaction.ToString().ToLowerInvariant(),
                new DollAnimation(
                    "BaseParam", (int)reaction, 3f));
        }
    }

    private void Start()
    {
        SetActivity(activity);
    }

    private void Update()
    {
        if (appliedActivity != activity)
            SetActivity(activity);
    }

    private void RegisterIdle(
        string mode, int index,
        float duration, int weight = 1)
    {
        model.AddIdleAnimation(
            new DollAnimation("BaseParam", index, duration),
            weight: weight,
            mode: mode);
    }

    public void SetActivity(PolyActivity value)
    {
        activity = value;

        gaze.SetEyeContact(
            value == PolyActivity.Listening);

        if (appliedActivity == value)
            return;

        // Let an active reaction finish before
        // switching the underlying idle mode.
        if (Time.realtimeSinceStartup < reactionEndsAt)
            return;

        appliedActivity = value;

        _ = model.ChangeIdlingModeAsync(
            value.ToString().ToLowerInvariant());
    }

    public void SetEmotion(string emotion, float duration)
    {
        model.FaceController.SetFace(
            new List<FaceExpression>
            {
                new FaceExpression(emotion, duration)
            });
    }

    public void PlayReaction(
        PolyReaction reaction,
        float duration = 3f,
        bool useDefaultFace = true)
    {
        duration = Mathf.Max(0.1f, duration);

        string name =
            reaction.ToString().ToLowerInvariant();

        model.Animate(new List<DollAnimation>
        {
            model.GetRegisteredAnimation(name, duration)
        });

        reactionEndsAt =
            Time.realtimeSinceStartup + duration;

        if (useDefaultFace)
            SetEmotion(GetDefaultFace(reaction), duration);
    }

    private string GetDefaultFace(PolyReaction reaction)
    {
        switch (reaction)
        {
            case PolyReaction.Wave:
            case PolyReaction.Energetic:
                return "Happy";

            case PolyReaction.Pout:
                return "Angry";

            case PolyReaction.Calm:
                return "Relaxed";

            case PolyReaction.Surprised:
                return "Surprised";

            default:
                return "Neutral";
        }
    }

    [ContextMenu("Test Selected Reaction")]
    private void TestSelectedReaction()
    {
        if (Application.isPlaying)
            PlayReaction(
                testReaction,
                testDuration,
                applyDefaultFace);
    }
}
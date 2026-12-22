using System.Collections.Generic;
using UnityEngine;
using ChatdollKit.Model;
using DollAnimation = ChatdollKit.Model.Animation;

[RequireComponent(typeof(ModelController))]
public class PolyAnimationTest : MonoBehaviour
{
    [SerializeField] private float gestureDuration = 3f;

    private ModelController model;

    private void Awake()
    {
        model = GetComponent<ModelController>();

        model.AddIdleAnimation(
            new DollAnimation("BaseParam", 0, 8f),
            weight: 3);

        model.AddIdleAnimation(
            new DollAnimation("BaseParam", 1, 5f),
            weight: 1);

        model.RegisterAnimation(
            "gesture",
            new DollAnimation(
                "BaseParam", 2, gestureDuration));
    }

    [ContextMenu("Test Gesture")]
    public void TestGesture()
    {
        if (!Application.isPlaying)
            return;

        model.Animate(new List<DollAnimation>
        {
            model.GetRegisteredAnimation("gesture")
        });

        model.FaceController.SetFace(
            new List<FaceExpression>
            {
                new FaceExpression(
                    "Happy", gestureDuration)
            });
    }
}
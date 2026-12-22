using System.Collections.Generic;
using UnityEngine;
using ChatdollKit.Model;

public class PolyExpressionTest : MonoBehaviour
{
    [SerializeField] private GameObject avatar;

    private void Start()
    {
        var faceController = GetComponent<FaceController>();

        faceController.Setup(avatar);

        var blink = GetComponent<PolyVrm10Blink>();
        blink.Setup(avatar);
        _ = blink.StartBlinkAsync();

        faceController.SetFace(new List<FaceExpression>
        {
            new FaceExpression("Neutral", 2f),
            new FaceExpression("Happy", 3f),
            new FaceExpression("Sad", 3f),
            new FaceExpression("Surprised", 3f),
            new FaceExpression("Angry", 3f),
            new FaceExpression("Relaxed", 3f),
            new FaceExpression("Neutral", 2f)
        });
    }
}
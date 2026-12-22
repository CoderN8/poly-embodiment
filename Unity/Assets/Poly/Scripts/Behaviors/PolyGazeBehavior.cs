using UnityEngine;

public class PolyGazeBehavior : MonoBehaviour
{
    [SerializeField] private Transform gazeTarget;
    [SerializeField] private bool maintainEyeContact;

    [Header("Gaze Timing")]
    [SerializeField] private float minInterval = 4f;
    [SerializeField] private float maxInterval = 8f;
    [SerializeField] private float minGlanceDuration = 0.5f;
    [SerializeField] private float maxGlanceDuration = 1.5f;

    [Header("Movement")]
    [SerializeField] private float horizontalRange = 0.4f;
    [SerializeField] private float verticalRange = 0.2f;
    [SerializeField] private float transitionSpeed = 8f;

    private Vector3 desiredPosition;
    private float nextChange;
    private bool lookingAway;

    private void Start()
    {
        nextChange = Time.unscaledTime +
            Random.Range(minInterval, maxInterval);
    }

    private void Update()
    {
        if (gazeTarget == null)
            return;

        if (maintainEyeContact)
        {
            desiredPosition = Vector3.zero;
            lookingAway = false;
            nextChange = Time.unscaledTime + minInterval;
        }
        else if (Time.unscaledTime >= nextChange)
        {
            lookingAway = !lookingAway;

            desiredPosition = lookingAway
                ? new Vector3(
                    Random.Range(-horizontalRange, horizontalRange),
                    Random.Range(-verticalRange, verticalRange),
                    0f)
                : Vector3.zero;

            nextChange = Time.unscaledTime + (lookingAway
                ? Random.Range(minGlanceDuration, maxGlanceDuration)
                : Random.Range(minInterval, maxInterval));
        }

        gazeTarget.localPosition = Vector3.Lerp(
            gazeTarget.localPosition,
            desiredPosition,
            1f - Mathf.Exp(-transitionSpeed *
                Time.unscaledDeltaTime));
    }

    public void SetEyeContact(bool enabled)
    {
        maintainEyeContact = enabled;
    }
}
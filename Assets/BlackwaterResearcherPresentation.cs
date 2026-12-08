using UnityEngine;

/// <summary>
/// Optional presentation layer for a rigged BLACKWATER researcher.
/// Adds restrained head tracking and drives existing Animator parameters when
/// the researcher is rescued. It does not create a fake humanoid mesh or replace
/// a production character model.
/// </summary>
[DisallowMultipleComponent]
public class BlackwaterResearcherPresentation : MonoBehaviour
{
    [Header("Rig References")]
    [Tooltip("Assign the character's Animator from the imported humanoid model.")]
    public Animator characterAnimator;
    [Tooltip("Assign the head bone from the imported rig. Leave empty to disable head tracking.")]
    public Transform headBone;
    [Tooltip("Optional override. If empty, the main player camera is used.")]
    public Transform gazeTarget;
    public BlackwaterRescueScientist rescueInteraction;

    [Header("Natural Head Movement")]
    [Range(0f, 1f)] public float gazeWeight = 0.35f;
    [Range(1f, 12f)] public float headTurnSmoothness = 4f;
    [Range(0f, 75f)] public float yawLimit = 38f;
    [Range(0f, 45f)] public float pitchLimit = 20f;
    [Min(0f)] public float gazeDistance = 5f;

    [Header("Animator Parameters")]
    public string rescuedBoolParameter = "IsRescued";
    public string rescueTriggerParameter = "Rescue";

    private Quaternion headRestLocalRotation;
    private bool hasHeadRestRotation;
    private bool rescueAnimationSent;
    private int rescuedBoolHash;
    private int rescueTriggerHash;
    private bool hasRescuedBool;
    private bool hasRescueTrigger;

    private void Awake()
    {
        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>();
        if (rescueInteraction == null)
            rescueInteraction = GetComponent<BlackwaterRescueScientist>();

        if (headBone != null)
        {
            headRestLocalRotation = headBone.localRotation;
            hasHeadRestRotation = true;
        }

        CacheAnimatorParameters();
        SyncRescueState();
    }

    private void CacheAnimatorParameters()
    {
        if (characterAnimator == null) return;
        rescuedBoolHash = Animator.StringToHash(rescuedBoolParameter);
        rescueTriggerHash = Animator.StringToHash(rescueTriggerParameter);
        foreach (AnimatorControllerParameter parameter in characterAnimator.parameters)
        {
            if (parameter.nameHash == rescuedBoolHash &&
                parameter.type == AnimatorControllerParameterType.Bool)
                hasRescuedBool = true;
            if (parameter.nameHash == rescueTriggerHash &&
                parameter.type == AnimatorControllerParameterType.Trigger)
                hasRescueTrigger = true;
        }
    }

    private void LateUpdate()
    {
        SyncRescueState();
        if (headBone == null || !hasHeadRestRotation || gazeWeight <= 0f)
            return;

        Transform target = gazeTarget;
        if (target == null && Camera.main != null)
            target = Camera.main.transform;
        if (target == null) return;

        Vector3 toTarget = target.position - headBone.position;
        if (toTarget.sqrMagnitude > gazeDistance * gazeDistance ||
            toTarget.sqrMagnitude < 0.001f)
            return;

        Transform reference = headBone.parent != null ? headBone.parent : transform;
        Vector3 localDirection = reference.InverseTransformDirection(toTarget.normalized);
        float yaw = Mathf.Clamp(Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg,
            -yawLimit, yawLimit) * gazeWeight;
        float pitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(localDirection.y, -1f, 1f)) * Mathf.Rad2Deg,
            -pitchLimit, pitchLimit) * gazeWeight;

        Quaternion desired = headRestLocalRotation * Quaternion.Euler(pitch, yaw, 0f);
        headBone.localRotation = Quaternion.Slerp(headBone.localRotation, desired,
            1f - Mathf.Exp(-headTurnSmoothness * Time.deltaTime));
    }

    private void SyncRescueState()
    {
        if (rescueInteraction == null || !rescueInteraction.IsRescued)
            return;

        if (characterAnimator != null && hasRescuedBool)
            characterAnimator.SetBool(rescuedBoolHash, true);

        if (!rescueAnimationSent && characterAnimator != null && hasRescueTrigger)
        {
            characterAnimator.SetTrigger(rescueTriggerHash);
            rescueAnimationSent = true;
        }
    }

    private void OnDisable()
    {
        if (headBone != null && hasHeadRestRotation)
            headBone.localRotation = headRestLocalRotation;
    }
}

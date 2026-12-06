using UnityEngine;

/// <summary>
/// Optional visual helper: follows a tracked controller transform.
/// Assign the XR controller's pose transform to trackedPose and this object's visual
/// (or put this component directly on the visual hand object).
/// </summary>
public class HandFollow : MonoBehaviour
{
    public Transform trackedPose;
    public Vector3 positionOffset;
    public Vector3 rotationOffset;

    void LateUpdate()
    {
        if (!trackedPose) return;
        transform.SetPositionAndRotation(
            trackedPose.TransformPoint(positionOffset),
            trackedPose.rotation * Quaternion.Euler(rotationOffset));
    }
}

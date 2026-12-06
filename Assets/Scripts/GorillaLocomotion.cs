using UnityEngine;

/// <summary>
/// Simple hand-push locomotion for a tracked VR rig.
/// Put this on the Rigidbody player root. Assign the tracked head and hand transforms.
/// The environment must have non-trigger colliders.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class GorillaLocomotion : MonoBehaviour
{
    [Header("Tracked transforms")]
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    [Header("Collision")]
    [Min(0.02f)] public float handRadius = 0.12f;
    public LayerMask locomotionLayers = ~0;

    [Header("Movement tuning")]
    [Range(0f, 1f)] public float velocityTransfer = 1f;
    public float maxPushSpeed = 7f;
    public float maxVelocity = 8f;

    Rigidbody body;
    Vector3 lastLeft;
    Vector3 lastRight;
    bool leftWasTouching;
    bool rightWasTouching;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    void Start()
    {
        if (leftHand) lastLeft = leftHand.position;
        if (rightHand) lastRight = rightHand.position;
    }

    void FixedUpdate()
    {
        Vector3 push = Vector3.zero;
        bool leftTouching = false;
        bool rightTouching = false;

        if (leftHand)
        {
            push += GetHandPush(leftHand.position, ref lastLeft, ref leftWasTouching, out leftTouching);
        }
        if (rightHand)
        {
            push += GetHandPush(rightHand.position, ref lastRight, ref rightWasTouching, out rightTouching);
        }

        if (leftTouching || rightTouching)
        {
            Vector3 horizontal = Vector3.ProjectOnPlane(push, Vector3.up);
            if (horizontal.magnitude > maxPushSpeed)
                horizontal = horizontal.normalized * maxPushSpeed;

            body.velocity += horizontal * velocityTransfer;
            Vector3 planar = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            if (planar.magnitude > maxVelocity)
                body.velocity = Vector3.Project(body.velocity, Vector3.up) + planar.normalized * maxVelocity;
        }

        if (leftHand) lastLeft = leftHand.position;
        if (rightHand) lastRight = rightHand.position;
    }

    Vector3 GetHandPush(Vector3 current, ref Vector3 previous, ref bool wasTouching, out bool touching)
    {
        Vector3 movement = current - previous;
        float distance = movement.magnitude;
        touching = Physics.CheckSphere(current, handRadius, locomotionLayers, QueryTriggerInteraction.Ignore);

        if (touching)
        {
            // Moving the hand into a solid surface moves the body in the opposite direction.
            Vector3 desiredBodyMove = -movement;
            if (distance > 0.0001f)
            {
                if (Physics.SphereCast(previous, handRadius, movement.normalized, out RaycastHit hit,
                    distance, locomotionLayers, QueryTriggerInteraction.Ignore))
                {
                    desiredBodyMove = Vector3.ProjectOnPlane(desiredBodyMove, hit.normal);
                }
            }
            wasTouching = true;
            return desiredBodyMove / Mathf.Max(Time.fixedDeltaTime, 0.0001f);
        }

        wasTouching = false;
        return Vector3.zero;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        if (leftHand) Gizmos.DrawWireSphere(leftHand.position, handRadius);
        if (rightHand) Gizmos.DrawWireSphere(rightHand.position, handRadius);
    }
}

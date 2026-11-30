using UnityEngine;

// Swings an obstacle back and forth like a pendulum.
// Put this on an empty PIVOT object placed at the TOP of the chain,
// with the chain and the ball as its children.
// If the ball has a collider, also add a Rigidbody with "Is Kinematic" ticked to the pivot
// and the script will move it through the physics system automatically.
public class PendulumSwing : MonoBehaviour
{
    public enum SwingAxis
    {
        X,
        Z
    }

    [Header("Swing")]
    [Tooltip("Z swings the ball left and right of the pivot. X swings it forward and back.")]
    public SwingAxis swingAxis = SwingAxis.Z;

    [Tooltip("How far it swings to each side, in degrees.")]
    [Range(0f, 90f)] public float maxAngle = 40f;

    [Tooltip("Seconds for one full swing there and back.")]
    [Min(0.2f)] public float period = 4f;

    [Header("Variation")]
    [Tooltip("Start at a random point in the swing so several pendulums are not in sync.")]
    public bool randomStart = true;

    [Tooltip("Used when Random Start is off. 0 = hanging straight and moving, 0.25 = at the far end.")]
    [Range(0f, 1f)] public float startOffset = 0f;

    Rigidbody body;
    bool useBody;
    Quaternion baseLocalRotation;
    float phase;

    void Awake()
    {
        baseLocalRotation = transform.localRotation;
        phase = randomStart ? Random.value : startOffset;

        useBody = TryGetComponent(out body) && body.isKinematic;
        if (useBody) body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        if (useBody) return;
        transform.localRotation = baseLocalRotation * Swing(Time.time);
    }

    void FixedUpdate()
    {
        if (!useBody) return;

        Quaternion parentRotation = transform.parent != null ? transform.parent.rotation : Quaternion.identity;
        body.MoveRotation(parentRotation * baseLocalRotation * Swing(Time.fixedTime));
    }

    // A smooth back-and-forth: fastest at the bottom, slowing to a stop at each end, like a real pendulum.
    Quaternion Swing(float time)
    {
        float angle = maxAngle * Mathf.Sin((time / Mathf.Max(period, 0.01f) + phase) * Mathf.PI * 2f);
        Vector3 axis = swingAxis == SwingAxis.X ? Vector3.right : Vector3.forward;
        return Quaternion.AngleAxis(angle, axis);
    }
}
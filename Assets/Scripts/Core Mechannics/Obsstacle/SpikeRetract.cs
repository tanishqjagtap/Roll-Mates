using UnityEngine;

// Put this on EACH spike. The spike sinks out of sight, waits, and rises again, on a timer.
// Heights are local Y, measured from where the spike sits now (so 0 = where it is in the scene).
// Optional: a kinematic Rigidbody on the spike keeps the moving collider reliable.
public class SpikeRetract : MonoBehaviour
{
    [Header("Heights (local Y from the starting position)")]
    public float topHeight = 0f;
    [Tooltip("Low enough that the spike is completely hidden and the log can pass.")]
    public float bottomHeight = -5.4f;

    [Header("Timer (seconds)")]
    [Min(0f)] public float timeUp = 2f;
    [Min(0f)] public float timeDown = 2f;
    [Tooltip("How long each trip down or up takes.")]
    [Min(0.05f)] public float moveTime = 0.4f;
    [Tooltip("Shifts this spike in the cycle, so neighbouring spikes can alternate.")]
    public float startDelay = 0f;

    Rigidbody body;
    bool useBody;
    Vector3 startLocal;

    void Awake()
    {
        startLocal = transform.localPosition;
        useBody = TryGetComponent(out body) && body.isKinematic;
        if (useBody) body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        if (!useBody) transform.localPosition = LocalPosition(Time.time);
    }

    void FixedUpdate()
    {
        if (!useBody) return;
        Vector3 local = LocalPosition(Time.fixedTime);
        body.MovePosition(transform.parent != null ? transform.parent.TransformPoint(local) : local);
    }

    Vector3 LocalPosition(float time)
    {
        return startLocal + Vector3.up * Height(time);
    }

    // One cycle: stay up, sink, stay hidden, rise. Computed from time, so no state to get out of sync.
    float Height(float time)
    {
        float t = Mathf.Repeat(time + startDelay, timeUp + moveTime + timeDown + moveTime);

        if (t < timeUp) return topHeight;
        t -= timeUp;
        if (t < moveTime) return Mathf.Lerp(topHeight, bottomHeight, Mathf.SmoothStep(0f, 1f, t / moveTime));
        t -= moveTime;
        if (t < timeDown) return bottomHeight;
        t -= timeDown;
        return Mathf.Lerp(bottomHeight, topHeight, Mathf.SmoothStep(0f, 1f, t / moveTime));
    }

    // Right-click the component > Self Check. Silence in the Console (no assert errors) = OK.
    [ContextMenu("Self Check")]
    void SelfCheck()
    {
        float savedDelay = startDelay;
        startDelay = 0f;

        Debug.Assert(Mathf.Abs(Height(0f) - topHeight) < 0.001f, "starts at the top");
        Debug.Assert(Mathf.Abs(Height(timeUp + moveTime * 0.5f) - (topHeight + bottomHeight) * 0.5f) < 0.001f, "halfway down");
        Debug.Assert(Mathf.Abs(Height(timeUp + moveTime + timeDown * 0.5f) - bottomHeight) < 0.001f, "hidden at the bottom");

        startDelay = savedDelay;
        Debug.Log("SpikeRetract self check finished.", this);
    }
}
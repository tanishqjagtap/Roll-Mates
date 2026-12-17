using UnityEngine;
using UnityEngine.Events;

// A launch pad. When the log touches it, the log is thrown into the air.
// The faster the log arrives, the higher and farther it flies.
// The players are children of the log, so they are carried along automatically.
//
// Setup: put this on the pad object, add a Box Collider with "Is Trigger" ticked
// that covers the pad and rises a few meters above it (the log must pass through it).
// The pad's blue arrow (Z) is used when the log is barely moving.
[RequireComponent(typeof(Collider))]
public class LaunchPad : MonoBehaviour
{
    [Header("Direction")]
    [Tooltip("ON: the log is thrown the way it is already moving. OFF: always along the pad's blue arrow (Z).")]
    [SerializeField] bool followLogMovement = true;

    [Tooltip("If the log is slower than this (m/s), the pad's own direction is used instead.")]
    [SerializeField, Min(0f)] float minSpeedToFollow = 0.5f;

    [Header("Strength")]
    [Tooltip("Upward speed every launch gets, in m/s. 8 is about 3 m of height.")]
    [SerializeField, Min(0f)] float baseUpSpeed = 8f;

    [Tooltip("Extra upward speed for every m/s of speed the log arrives with.")]
    [SerializeField, Min(0f)] float upSpeedPerSpeed = 0.8f;

    [Tooltip("Forward speed every launch gets, in m/s.")]
    [SerializeField, Min(0f)] float baseForwardSpeed = 3f;

    [Tooltip("How much of the log's own speed is added to the forward throw. 1 = keeps its speed, 2 = doubles it.")]
    [SerializeField, Min(0f)] float forwardSpeedMultiplier = 1.5f;

    [Tooltip("Safety limits so a very fast log is not thrown out of the level.")]
    [SerializeField, Min(0f)] float maxForwardSpeed = 14f;
    [SerializeField, Min(0f)] float maxUpSpeed = 16f;

    [Header("Other")]
    [Tooltip("Seconds before the pad can launch again.")]
    [SerializeField, Min(0f)] float cooldown = 1f;

    [Tooltip("Sound, particles or a pad animation can be hooked up here.")]
    public UnityEvent onLaunch;

    [Header("Scene view preview")]
    [Tooltip("Select the pad to see the path a log with this speed would fly (approximate, air drag makes real flights a little shorter).")]
    [SerializeField, Min(0f)] float previewLogSpeed = 4f;

    float nextAllowedTime;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (Time.time < nextAllowedTime) return;

        // Anything that belongs to the log counts. Everything else is ignored.
        LogMovement log = other.GetComponentInParent<LogMovement>();
        if (log == null) return;

        Rigidbody body = log.GetComponent<Rigidbody>();
        if (body == null) return;

        Vector3 flatVelocity = body.linearVelocity;
        flatVelocity.y = 0f;
        float speed = flatVelocity.magnitude;

        // Which way to throw: where the log is heading, or the pad's own direction.
        Vector3 direction = (followLogMovement && speed >= minSpeedToFollow)
            ? flatVelocity / speed
            : PadDirection();

        Launch(body, direction, speed);

        nextAllowedTime = Time.time + cooldown;
        onLaunch.Invoke();
    }

    void Launch(Rigidbody body, Vector3 direction, float arrivalSpeed)
    {
        float forward = Mathf.Min(baseForwardSpeed + arrivalSpeed * forwardSpeedMultiplier, maxForwardSpeed);
        float up = Mathf.Min(baseUpSpeed + arrivalSpeed * upSpeedPerSpeed, maxUpSpeed);

        body.linearVelocity = direction * forward + Vector3.up * up;
    }

    // The pad's blue arrow, flattened onto the ground.
    Vector3 PadDirection()
    {
        Vector3 direction = transform.forward;
        direction.y = 0f;
        return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
    }

    // Draws the flight path in the Scene view while the pad is selected.
    void OnDrawGizmosSelected()
    {
        float forward = Mathf.Min(baseForwardSpeed + previewLogSpeed * forwardSpeedMultiplier, maxForwardSpeed);
        float up = Mathf.Min(baseUpSpeed + previewLogSpeed * upSpeedPerSpeed, maxUpSpeed);

        Vector3 velocity = PadDirection() * forward + Vector3.up * up;
        Vector3 position = transform.position;
        float startHeight = position.y;

        Gizmos.color = Color.cyan;
        const float step = 0.1f;
        for (int i = 0; i < 80; i++)
        {
            Vector3 next = position + velocity * step + 0.5f * Physics.gravity * step * step;
            velocity += Physics.gravity * step;
            Gizmos.DrawLine(position, next);
            position = next;

            if (position.y < startHeight - 2f) break; // came back down
        }
        Gizmos.DrawWireSphere(position, 0.6f);
    }
}

using UnityEngine;

public class LogAnimationController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody logRigidbody;
    public Animator player1Animator;
    public Animator player2Animator;

    [Header("Animation Settings")]
    public float maxAnimationSpeed = 5f;
    public float deadZone = 0.15f;
    public float transitionSmoothness = 0.15f;

    [Header("Character Settings")]
    public bool invertPlayer1;
    public bool invertPlayer2;

    private void Update()
    {
        if (logRigidbody == null) return;

        // Get log movement along its local forward direction
        float velocity = Vector3.Dot(
            logRigidbody.linearVelocity,
            transform.forward
        );

        // Normalize animation speed
        float speed = velocity / maxAnimationSpeed;

        // Clamp between -1 and 1
        speed = Mathf.Clamp(speed, -1f, 1f);

        // Prevent unwanted animation when barely moving
        if (Mathf.Abs(velocity) < deadZone)
        {
            speed = 0f;
        }

        // Update both players
        UpdatePlayer(player1Animator,
            invertPlayer1 ? -speed : speed);

        UpdatePlayer(player2Animator,
            invertPlayer2 ? -speed : speed);
    }

    private void UpdatePlayer(Animator animator, float speed)
    {
        if (animator == null) return;

        animator.SetFloat(
            "Speed",
            speed,
            transitionSmoothness,
            Time.deltaTime
        );
    }
}


using UnityEngine;

public class LogCharacterAnimation : MonoBehaviour
{
    public Animator leftPlayerAnimator;
    public Animator rightPlayerAnimator;

    void Update()
    {
        // Left player: WASD
        bool leftForward = Input.GetKey(KeyCode.W);
        bool leftBackward = Input.GetKey(KeyCode.S);

        // Right player: Arrow keys
        bool rightForward = Input.GetKey(KeyCode.UpArrow);
        bool rightBackward = Input.GetKey(KeyCode.DownArrow);

        UpdateAnimation(leftPlayerAnimator, leftForward, leftBackward);
        UpdateAnimation(rightPlayerAnimator, rightForward, rightBackward);
    }

    void UpdateAnimation(Animator animator, bool forward, bool backward)
    {
        if (animator == null) return;

        animator.SetBool("IsMovingForward", forward);
        animator.SetBool("IsMovingBackward", backward);
    }
}

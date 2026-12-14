
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Hover Settings")]
    public float hoverScale = 1.12f;
    public float animationSpeed = 0.15f;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(1f, 0.75f, 0.3f);

    private TMP_Text buttonText;
    private Vector3 originalScale;
    private Coroutine animationRoutine;

    void Awake()
    {
        buttonText = GetComponentInChildren<TMP_Text>();
        originalScale = transform.localScale;

        if (buttonText != null)
            buttonText.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        AnimateButton(hoverScale, hoverColor);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        AnimateButton(1f, normalColor);
    }

    void AnimateButton(float scale, Color color)
    {
        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(Animate(scale, color));
    }

    IEnumerator Animate(float targetScale, Color targetColor)
    {
        Vector3 startScale = transform.localScale;
        Color startColor = buttonText.color;

        float elapsed = 0f;

        while (elapsed < animationSpeed)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / animationSpeed);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale = Vector3.Lerp(
                startScale,
                originalScale * targetScale,
                t
            );

            buttonText.color = Color.Lerp(startColor, targetColor, t);

            yield return null;
        }

        transform.localScale = originalScale * targetScale;
        buttonText.color = targetColor;

        animationRoutine = null;
    }
}

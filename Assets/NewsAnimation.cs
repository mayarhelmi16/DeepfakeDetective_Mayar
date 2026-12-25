
using UnityEngine;
using System.Collections;

public class NewsPopupAnimation : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float animationDuration = 0.6f;
    public float startScale = 0.75f;

    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void PlayAnimation()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(Popup());
    }

    IEnumerator Popup()
    {
        float elapsed = 0f;

        canvasGroup.alpha = 0f;
        rectTransform.localScale = Vector3.one * startScale;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);

            // Smooth ease-out animation
            float smooth = 1f - Mathf.Pow(1f - t, 3f);

            canvasGroup.alpha = smooth;
            rectTransform.localScale =
                Vector3.one * Mathf.Lerp(startScale, 1f, smooth);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        rectTransform.localScale = Vector3.one;
    }
}

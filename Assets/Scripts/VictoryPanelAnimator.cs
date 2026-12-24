
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class VictoryPanelAnimator : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float startScale = 0.9f;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if (canvasGroup == null)
            return;

        StopAllCoroutines();
        StartCoroutine(AnimateAppearance());
    }

    private IEnumerator AnimateAppearance()
    {
        canvasGroup.alpha = 0f;
        rectTransform.localScale = Vector3.one * startScale;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);

            canvasGroup.alpha = eased;
            rectTransform.localScale = Vector3.Lerp(
                Vector3.one * startScale,
                Vector3.one,
                eased
            );

            yield return null;
        }

        canvasGroup.alpha = 1f;
        rectTransform.localScale = Vector3.one;
    }
}

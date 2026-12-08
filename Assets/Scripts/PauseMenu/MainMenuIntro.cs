
using System.Collections;
using UnityEngine;

public class MainMenuIntro : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private RectTransform title;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float titleDuration = 0.8f;

    private void Start()
    {
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        menuGroup.alpha = 0f;
        title.localScale = Vector3.one * 0.7f;

        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime / fadeDuration;

            menuGroup.alpha = Mathf.SmoothStep(0f, 1f, time);

            yield return null;
        }

        menuGroup.alpha = 1f;

        time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime / titleDuration;

            float t = Mathf.Clamp01(time);

            // Slight overshoot for a cartoon-like pop.
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.12f;

            title.localScale = Vector3.one * Mathf.Lerp(0.7f, scale, t);

            yield return null;
        }

        title.localScale = Vector3.one;
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public CanvasGroup FadeGroup;
    public float FadeDuration = 0.6f;
    public bool FadeInOnStart = true;
    private bool _isTransitioning;
    private void Start()
    {
        if (FadeGroup == null)
        {
            return;
        }
        if (FadeInOnStart)
        {
            FadeGroup.alpha = 1f;
            FadeGroup.blocksRaycasts = true;
            StartCoroutine(FadeRoutine(1f, 0f));
        }
        else
        {
            FadeGroup.alpha = 0f;
            FadeGroup.blocksRaycasts = false;
        }
    }
    public void LoadSceneWithFade(string sceneName)
    {
        if (_isTransitioning)
        {
            return;
        }
        StartCoroutine(FadeAndLoadRoutine(sceneName));
    }

    private IEnumerator FadeAndLoadRoutine(string sceneName)
    {
        _isTransitioning = true;
        if (FadeGroup != null)
        {
            FadeGroup.blocksRaycasts = true;
            yield return StartCoroutine(FadeRoutine(FadeGroup.alpha, 1f));
        }
        SceneManager.LoadScene(sceneName);
    }
    private IEnumerator FadeRoutine(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        while (elapsed < FadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / FadeDuration);
            FadeGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, progress);
            yield return null;
        }
        FadeGroup.alpha = endAlpha;
        if (endAlpha <= 0.01f)
        {
            FadeGroup.blocksRaycasts = false;
        }
    }
}
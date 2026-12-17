using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    [SerializeField] CanvasGroup fadeGroup;
    [SerializeField] float fadeDuration = 0.45f;

    bool isLoading;

    void Awake()
    {
        Instance = this;
        fadeGroup.alpha = 1f;
        fadeGroup.blocksRaycasts = true;
    }

    void Start()
    {
        fadeGroup.DOFade(0f, fadeDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => fadeGroup.blocksRaycasts = false);
    }

    public void FadeTo(string sceneName, float delay = 0f)
    {
        if (isLoading) return;
        isLoading = true;

        fadeGroup.blocksRaycasts = true;
        fadeGroup.DOKill();
        fadeGroup.DOFade(1f, fadeDuration)
            .SetDelay(delay)
            .SetEase(Ease.InQuad)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(sceneName);
            });
    }
}

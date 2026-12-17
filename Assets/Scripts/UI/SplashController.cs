using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SplashController : MonoBehaviour
{
    [Header("Logo")]
    [SerializeField] RectTransform logo;
    [SerializeField] CanvasGroup logoGroup;

    [Header("Loading bar")]
    [SerializeField] CanvasGroup barGroup;
    [SerializeField] RectTransform bar;
    [SerializeField] Image barFill;
    [SerializeField] RectTransform barCandy;
    [SerializeField] TMP_Text loadingText;

    [Header("Timing")]
    [SerializeField] float loadDuration = 2.6f;
    [SerializeField] string nextSceneName = "MainMenu";

    IEnumerator Start()
    {
        logo.localScale = Vector3.one * 0.4f;
        logoGroup.alpha = 0f;
        barGroup.alpha = 0f;
        barFill.fillAmount = 0f;
        MoveCandy(0f);

        // 1) logo pops in
        logoGroup.DOFade(1f, 0.6f);
        yield return logo.DOScale(1f, 0.8f).SetEase(Ease.OutBack).WaitForCompletion();

        // 2) bar fills up, candy rolls along the edge
        barGroup.DOFade(1f, 0.3f);
        barCandy.DOLocalRotate(new Vector3(0f, 0f, -720f), loadDuration, RotateMode.FastBeyond360).SetEase(Ease.InOutSine);
        yield return barFill.DOFillAmount(1f, loadDuration)
            .SetEase(Ease.InOutSine)
            .OnUpdate(() =>
            {
                MoveCandy(barFill.fillAmount);
                loadingText.text = "loading... " + Mathf.RoundToInt(barFill.fillAmount * 100f) + "%";
            })
            .WaitForCompletion();

        // 3) done!
        loadingText.text = "ready!";
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPop();
        bar.DOPunchScale(new Vector3(0.12f, 0.25f, 0f), 0.45f, 7);
        barCandy.DOPunchScale(Vector3.one * 0.5f, 0.45f, 7);
        yield return logo.DOPunchScale(Vector3.one * 0.15f, 0.5f, 6).WaitForCompletion();

        yield return new WaitForSeconds(0.3f);

        // 4) fade out and open the menu
        SceneFader.Instance.FadeTo(nextSceneName);
    }

    void MoveCandy(float t)
    {
        float width = bar.rect.width;
        barCandy.anchoredPosition = new Vector2(Mathf.Lerp(-width * 0.5f, width * 0.5f, t), barCandy.anchoredPosition.y);
    }
}

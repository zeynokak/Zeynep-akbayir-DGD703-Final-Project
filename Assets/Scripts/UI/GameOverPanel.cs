using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PopupPanel))]
public class GameOverPanel : MonoBehaviour
{
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text messageText;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text bestText;
    [SerializeField] Button restartButton;
    [SerializeField] Button mainMenuButton;
    [SerializeField] RectTransform[] stars;

    [SerializeField] Color winColor = new Color32(0x8F, 0xBF, 0xAD, 0xFF);
    [SerializeField] Color loseColor = new Color32(0x9C, 0xB4, 0xD0, 0xFF);

    [SerializeField] string gameSceneName = "Game";
    [SerializeField] string mainMenuSceneName = "MainMenu";

    PopupPanel popup;

    public void Show(bool won, int score, int best, bool newBest)
    {
        popup = GetComponent<PopupPanel>();
        gameObject.SetActive(true);

        restartButton.onClick.RemoveAllListeners();
        mainMenuButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() => SceneFader.Instance.FadeTo(gameSceneName, 0.1f));
        mainMenuButton.onClick.AddListener(() => SceneFader.Instance.FadeTo(mainMenuSceneName, 0.1f));

        titleText.text = won ? "You Win!" : "Game Over";
        titleText.color = won ? winColor : loseColor;
        messageText.text = won ? "You survived the sugar rain!" : "Too many sweets... tummy ache!";
        bestText.text = newBest ? "New best!" : "Best: " + best;
        scoreText.text = "Score: 0";

        foreach (var star in stars) star.localScale = Vector3.zero;

        // short pause so the player sees what hit them before the panel pops
        DOVirtual.DelayedCall(0.6f, () =>
        {
            popup.Show(() => Celebrate(won, score, newBest));
        }).SetLink(gameObject);
    }

    void Celebrate(bool won, int score, bool newBest)
    {
        int shown = 0;
        DOTween.To(() => shown, v =>
            {
                shown = v;
                scoreText.text = "Score: " + v;
            }, score, Mathf.Clamp(score * 0.03f, 0.3f, 1.2f))
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                scoreText.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 6).SetLink(gameObject);
                if (newBest) bestText.transform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 6).SetLink(gameObject);
            });

        titleText.transform.DOScale(1.06f, 0.8f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);

        if (!won) return;

        for (int i = 0; i < stars.Length; i++)
        {
            RectTransform star = stars[i];
            star.DOScale(1f, 0.4f).SetDelay(i * 0.12f).SetEase(Ease.OutBack).SetLink(star.gameObject);
            star.DOLocalRotate(new Vector3(0f, 0f, 360f), 6f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear).SetLoops(-1).SetLink(star.gameObject);
        }
    }
}

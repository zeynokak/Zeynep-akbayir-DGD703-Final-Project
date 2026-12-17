using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [SerializeField] TMP_Text timeText;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] Image[] hearts;
    [SerializeField] TMP_Text countdownText;
    [SerializeField] CanvasGroup hintGroup;
    [SerializeField] Color timeWarningColor = new Color32(0xDC, 0x90, 0xB7, 0xFF);

    Color timeNormalColor;
    int lastShownSecond = -1;
    int livesShown;

    public void Init(int lives, float duration)
    {
        timeNormalColor = timeText.color;
        livesShown = lives;
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].gameObject.SetActive(i < lives);

        SetScore(0, false);
        SetTime(duration);
        countdownText.gameObject.SetActive(false);
    }

    public IEnumerator PlayCountdown()
    {
        countdownText.gameObject.SetActive(true);
        string[] steps = { "3", "2", "1", "Go!" };

        foreach (string step in steps)
        {
            countdownText.text = step;
            countdownText.alpha = 1f;
            countdownText.transform.localScale = Vector3.one * 2f;

            if (AudioManager.Instance != null) AudioManager.Instance.PlayPop();

            yield return DOTween.Sequence()
                .Append(countdownText.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack))
                .AppendInterval(0.3f)
                .Append(countdownText.DOFade(0f, 0.2f))
                .SetLink(gameObject)
                .WaitForCompletion();
        }

        countdownText.gameObject.SetActive(false);

        if (hintGroup != null)
            hintGroup.DOFade(0f, 0.6f).SetDelay(2.5f).SetLink(gameObject);
    }

    public void SetTime(float secondsLeft)
    {
        int seconds = Mathf.CeilToInt(secondsLeft);
        if (seconds == lastShownSecond) return;
        lastShownSecond = seconds;

        timeText.text = "Time: " + seconds;

        // last 10 seconds: tick in pink
        if (seconds <= 10 && seconds > 0)
        {
            timeText.color = timeWarningColor;
            timeText.transform.DOKill(true);
            timeText.transform.DOPunchScale(Vector3.one * 0.25f, 0.3f, 6).SetLink(gameObject);
        }
        else
        {
            timeText.color = timeNormalColor;
        }
    }

    public void SetScore(int score, bool animate = true)
    {
        scoreText.text = "Score: " + score;
        if (!animate) return;

        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(Vector3.one * 0.2f, 0.25f, 6).SetLink(gameObject);
    }

    public void SetLives(int lives)
    {
        for (int i = lives; i < livesShown && i < hearts.Length; i++)
        {
            Transform heart = hearts[i].transform;
            heart.DOKill();
            DOTween.Sequence()
                .Append(heart.DOScale(1.4f, 0.12f))
                .Append(heart.DOScale(0f, 0.25f).SetEase(Ease.InBack))
                .Join(heart.DOLocalRotate(new Vector3(0f, 0f, 90f), 0.25f))
                .SetLink(heart.gameObject);
        }

        for (int i = 0; i < lives && i < hearts.Length; i++)
            hearts[i].transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 6).SetLink(hearts[i].gameObject);

        livesShown = lives;
    }
}

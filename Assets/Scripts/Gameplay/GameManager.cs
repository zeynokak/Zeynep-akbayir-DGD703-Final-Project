using System.Collections;
using DG.Tweening;
using UnityEngine;

public enum GameState
{
    Countdown,
    Playing,
    Paused,
    Ended
}

public class GameManager : MonoBehaviour
{
    public const string BestScoreKey = "BestScore";

    public static GameManager Instance { get; private set; }

    [SerializeField] float roundDuration = 40f;
    [SerializeField] int maxLives = 3;
    [SerializeField] int livesBonus = 10;
    [SerializeField] int coinValue = 5;

    [Header("References")]
    [SerializeField] PlayerController player;
    [SerializeField] SweetSpawner spawner;
    [SerializeField] HudController hud;
    [SerializeField] GameOverPanel gameOverPanel;
    [SerializeField] RectTransform shakeTarget;

    public GameState State { get; private set; }
    public float TimeLeft { get; private set; }
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public float Progress => 1f - TimeLeft / roundDuration;
    public bool IsPlaying => State == GameState.Playing;

    GameState stateBeforePause;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    IEnumerator Start()
    {
        TimeLeft = roundDuration;
        Lives = maxLives;
        Score = 0;

        hud.Init(maxLives, roundDuration);
        State = GameState.Countdown;

        yield return hud.PlayCountdown();

        State = GameState.Playing;
        spawner.Begin();
    }

    void Update()
    {
        if (State != GameState.Playing) return;

        TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
        hud.SetTime(TimeLeft);

        if (TimeLeft <= 0f)
            EndGame(true);
    }

    public void AddScore(int amount)
    {
        if (State != GameState.Playing) return;
        Score += amount;
        hud.SetScore(Score);
        player.OnSweetDodged();
    }

    public void CollectCoin()
    {
        if (State != GameState.Playing) return;
        Score += coinValue;
        hud.SetScore(Score);
        player.OnCoinCollected();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();
    }

    public void PlayerHit()
    {
        if (State != GameState.Playing) return;

        Lives--;
        hud.SetLives(Lives);
        player.OnHit();
        shakeTarget.DOKill(true);
        shakeTarget.DOShakeAnchorPos(0.35f, 22f, 18).SetLink(shakeTarget.gameObject);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();

        if (Lives <= 0)
            EndGame(false);
    }

    public void SetPaused(bool paused)
    {
        if (paused)
        {
            if (State == GameState.Ended || State == GameState.Paused) return;
            stateBeforePause = State;
            State = GameState.Paused;
            Time.timeScale = 0f;
        }
        else
        {
            if (State != GameState.Paused) return;
            State = stateBeforePause;
            Time.timeScale = 1f;
        }

        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicDucked(paused);
    }

    void EndGame(bool won)
    {
        State = GameState.Ended;
        spawner.Stop();
        spawner.ClearAll();

        if (won) Score += Lives * livesBonus;

        int best = PlayerPrefs.GetInt(BestScoreKey, 0);
        bool newBest = Score > best;
        if (newBest)
        {
            best = Score;
            PlayerPrefs.SetInt(BestScoreKey, best);
            PlayerPrefs.Save();
        }

        if (AudioManager.Instance != null)
        {
            if (won) AudioManager.Instance.PlayWin();
            else AudioManager.Instance.PlayLose();
        }

        player.OnGameEnded(won);
        gameOverPanel.Show(won, Score, best, newBest);
    }
}

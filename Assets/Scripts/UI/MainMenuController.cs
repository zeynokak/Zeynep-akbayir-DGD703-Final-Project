using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button playButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Button quitButton;
    [SerializeField] SettingsPanel settingsPanel;
    [SerializeField] TMP_Text bestScoreText;
    [SerializeField] string gameSceneName = "Game";

    void Awake()
    {
        playButton.onClick.AddListener(OnPlay);
        settingsButton.onClick.AddListener(OnSettings);
        quitButton.onClick.AddListener(OnQuit);
    }

    void Start()
    {
        int best = PlayerPrefs.GetInt(GameManager.BestScoreKey, 0);
        bestScoreText.text = best > 0 ? "Best: " + best : "";

        PlayButtonsIntro();
    }

    void PlayButtonsIntro()
    {
        Button[] buttons = { playButton, settingsButton, quitButton };
        for (int i = 0; i < buttons.Length; i++)
        {
            Transform t = buttons[i].transform;
            t.localScale = Vector3.zero;
            t.DOScale(1f, 0.45f)
                .SetDelay(0.6f + i * 0.1f)
                .SetEase(Ease.OutBack)
                .SetLink(t.gameObject);
        }
    }

    void OnPlay()
    {
        SceneFader.Instance.FadeTo(gameSceneName, 0.15f);
    }

    void OnSettings()
    {
        settingsPanel.Open();
    }

    void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

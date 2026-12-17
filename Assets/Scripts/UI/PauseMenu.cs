using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] PopupPanel pausePanel;
    [SerializeField] Button pauseButton;
    [SerializeField] Button resumeButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Button mainMenuButton;
    [SerializeField] SettingsPanel settingsPanel;
    [SerializeField] string mainMenuSceneName = "MainMenu";

    bool settingsOpen;

    void Awake()
    {
        pauseButton.onClick.AddListener(Pause);
        resumeButton.onClick.AddListener(Resume);
        settingsButton.onClick.AddListener(OpenSettings);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        settingsPanel.Closed += OnSettingsClosed;
    }

    void OnDestroy()
    {
        if (settingsPanel != null) settingsPanel.Closed -= OnSettingsClosed;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)
        {
            if (settingsOpen) settingsPanel.Close();
            else if (pausePanel.IsOpen) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State == GameState.Ended || gm.State == GameState.Paused) return;

        gm.SetPaused(true);
        pausePanel.Show();
    }

    public void Resume()
    {
        if (!pausePanel.IsOpen) return;
        pausePanel.Hide(() =>
        {
            if (GameManager.Instance != null) GameManager.Instance.SetPaused(false);
        });
    }

    void OpenSettings()
    {
        settingsOpen = true;
        pausePanel.Hide();
        settingsPanel.Open();
    }

    void OnSettingsClosed()
    {
        if (!settingsOpen) return;
        settingsOpen = false;
        pausePanel.Show();
    }

    void GoToMainMenu()
    {
        SceneFader.Instance.FadeTo(mainMenuSceneName, 0.1f);
    }
}

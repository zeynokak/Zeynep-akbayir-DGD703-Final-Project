using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PopupPanel))]
public class SettingsPanel : MonoBehaviour
{
    const string QualityKey = "QualityLevel";

    [SerializeField] Slider volumeSlider;
    [SerializeField] TMP_Text volumeValueText;
    [SerializeField] Toggle musicToggle;
    [SerializeField] TMP_Text musicValueText;
    [SerializeField] TMP_Dropdown qualityDropdown;
    [SerializeField] Button backButton;

    PopupPanel popup;

    public event Action Closed;

    void Awake()
    {
        popup = GetComponent<PopupPanel>();

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        musicToggle.onValueChanged.AddListener(OnMusicChanged);
        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        backButton.onClick.AddListener(Close);

        if (PlayerPrefs.HasKey(QualityKey))
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt(QualityKey), true);
    }

    public void Open()
    {
        if (popup == null) popup = GetComponent<PopupPanel>();
        popup.Show();
        LoadValues();
    }

    public void Close()
    {
        PlayerPrefs.Save();
        popup.Hide(() => Closed?.Invoke());
    }

    void LoadValues()
    {
        var audio = AudioManager.Instance;
        float volume = audio != null ? audio.Volume : AudioListener.volume;
        bool musicOn = audio == null || audio.MusicOn;

        volumeSlider.SetValueWithoutNotify(volume);
        UpdateVolumeLabel(volume);

        musicToggle.SetIsOnWithoutNotify(musicOn);
        musicToggle.GetComponent<ToggleSwitch>().Snap(musicOn);
        musicValueText.text = musicOn ? "On" : "Off";

        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        qualityDropdown.RefreshShownValue();
    }

    void OnVolumeChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.Volume = value;
        else AudioListener.volume = value;
        UpdateVolumeLabel(value);
    }

    void UpdateVolumeLabel(float value)
    {
        volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    void OnMusicChanged(bool isOn)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.MusicOn = isOn;
        musicValueText.text = isOn ? "On" : "Off";
    }

    void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index, true);
        PlayerPrefs.SetInt(QualityKey, index);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
    }
}

using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    const string VolumeKey = "MasterVolume";
    const string MusicKey = "MusicOn";

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] AudioClip clickClip;
    [SerializeField] AudioClip popClip;
    [SerializeField] AudioClip hitClip;
    [SerializeField] AudioClip winClip;
    [SerializeField] AudioClip loseClip;
    [SerializeField] AudioClip coinClip;

    float musicBaseVolume;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicBaseVolume = musicSource.volume;
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        musicSource.mute = PlayerPrefs.GetInt(MusicKey, 1) == 0;

        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public float Volume
    {
        get => AudioListener.volume;
        set
        {
            AudioListener.volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        }
    }

    public bool MusicOn
    {
        get => !musicSource.mute;
        set
        {
            musicSource.mute = !value;
            PlayerPrefs.SetInt(MusicKey, value ? 1 : 0);
        }
    }

    // quieter music while the pause menu is open
    public void SetMusicDucked(bool ducked)
    {
        musicSource.volume = ducked ? musicBaseVolume * 0.4f : musicBaseVolume;
    }

    public void PlayClick() => Play(clickClip, 0.9f);
    public void PlayPop() => Play(popClip, 0.5f);
    public void PlayHit() => Play(hitClip, 1f);
    public void PlayWin() => Play(winClip, 1f);
    public void PlayLose() => Play(loseClip, 1f);
    public void PlayCoin() => Play(coinClip, 0.8f);

    void Play(AudioClip clip, float volume)
    {
        if (clip == null) return;
        sfxSource.pitch = Random.Range(0.95f, 1.05f);
        sfxSource.PlayOneShot(clip, volume);
    }
}

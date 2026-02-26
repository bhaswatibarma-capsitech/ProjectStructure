using UnityEngine;

public class AudioManager : ManagerBase<AudioManager>
{
    protected override bool ShouldPersist => false; //you can set the value according to the need of dont destroy load or not

    [Header("Audio Data")]
    [SerializeField] private AudioData audioData;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource loopSource;

    private const string MUSIC_KEY = "AUDIO_MUSIC";
    private const string SFX_KEY = "AUDIO_SFX";

    private bool musicEnabled = true;
    private bool sfxEnabled = true;

    [Range(0f, 1f)]
    [SerializeField] private float defaultMusicVolume = 0.7f;

    [Range(0f, 1f)]
    [SerializeField] private float defaultSfxVolume = 1f;

    protected override void Awake()
    {
        base.Awake();

        InitializeSources();
        LoadSettings();
    }

    private void InitializeSources()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        loopSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.volume = defaultMusicVolume;

        sfxSource.volume = defaultSfxVolume;
        loopSource.loop = true;
    }

    private void LoadSettings()
    {
        musicEnabled = PlayerPrefs.GetInt(MUSIC_KEY, 1) == 1;
        sfxEnabled = PlayerPrefs.GetInt(SFX_KEY, 1) == 1;
        ApplySettings();
    }

    private void ApplySettings()
    {
        musicSource.mute = !musicEnabled;
        sfxSource.mute = !sfxEnabled;
        loopSource.mute = !sfxEnabled;
    }

    #region Music

    public void PlayMusic(int index, bool loop = true)
    {
        if (!musicEnabled || audioData == null) return;
        if (index < 0 || index >= audioData.musicClips.Count) return;

        AudioClip clip = audioData.musicClips[index];

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop();

    #endregion

    #region SFX

    public void PlaySfx(int index)
    {
        if (!sfxEnabled || audioData == null) return;
        if (index < 0 || index >= audioData.sfxClips.Count) return;

        sfxSource.PlayOneShot(audioData.sfxClips[index]);
    }

    public void PlayLoop(int index)
    {
        if (!sfxEnabled || audioData == null) return;
        if (index < 0 || index >= audioData.sfxClips.Count) return;

        AudioClip clip = audioData.sfxClips[index];

        if (loopSource.clip == clip && loopSource.isPlaying)
            return;

        loopSource.clip = clip;
        loopSource.Play();
    }

    public void StopLoop() => loopSource.Stop();

    #endregion

    #region Settings

    public void SetMusicEnabled(bool value)
    {
        musicEnabled = value;
        PlayerPrefs.SetInt(MUSIC_KEY, value ? 1 : 0);
        PlayerPrefs.Save();
        ApplySettings();
    }

    public void SetSfxEnabled(bool value)
    {
        sfxEnabled = value;
        PlayerPrefs.SetInt(SFX_KEY, value ? 1 : 0);
        PlayerPrefs.Save();
        ApplySettings();
    }

    #endregion
}

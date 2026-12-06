using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource menuMusic;
    [SerializeField] private AudioSource gameMusic;
    [SerializeField] private AudioMixer mixer;

    private const string MasterKey = "WitchOutlast.Audio.Master";
    private const string MusicKey = "WitchOutlast.Audio.Music";
    private const string SfxKey = "WitchOutlast.Audio.SFX";

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    private void Awake()
    {
        Instance = this;
        MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, 1f));
        MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 1f));
        SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 1f));
    }

    private void Start()
    {
        ApplyVolume("MasterVolume", MasterVolume);
        ApplyVolume("MusicVolume", MusicVolume);
        ApplyVolume("SfxVolume", SfxVolume);
        PlayMenuMusic();
    }

    public void SetMasterVolume(float volume)
    {
        MasterVolume = Mathf.Clamp01(volume);
        ApplyVolume("MasterVolume", MasterVolume);
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        ApplyVolume("MusicVolume", MusicVolume);
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
    }

    public void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);
        ApplyVolume("SfxVolume", SfxVolume);
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
    }

    private void ApplyVolume(string parameter, float volume)
    {
        if (mixer != null)
        {
            float decibels = volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;
            mixer.SetFloat(parameter, decibels);
        }
    }

    public void SaveVolumeSettings()
    {
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            SaveVolumeSettings();
        }
    }

    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic, gameMusic);
    }

    public void PlayGameMusic()
    {
        PlayMusic(gameMusic, menuMusic);
    }

    private void PlayMusic(AudioSource music, AudioSource previousMusic)
    {
        previousMusic.Stop();

        if (!music.isPlaying)
        {
            music.Play();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SaveVolumeSettings();
            Instance = null;
        }
    }
}

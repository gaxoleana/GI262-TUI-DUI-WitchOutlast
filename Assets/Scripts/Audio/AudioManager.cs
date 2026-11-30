using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource menuMusic;
    [SerializeField] private AudioSource gameMusic;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayMenuMusic();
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
            Instance = null;
        }
    }
}

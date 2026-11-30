
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource menuMusic;
    public AudioSource gameMusic;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayMenuMusic();
    }

    // เพลงหน้าเมนู
    public void PlayMenuMusic()
    {
        gameMusic.Stop();

        if (!menuMusic.isPlaying)
        {
            menuMusic.Play();
        }
    }

    // เพลงตอนเล่นเกม
    public void PlayGameMusic()
    {
        menuMusic.Stop();

        if (!gameMusic.isPlaying)
        {
            gameMusic.Play();
        }
    }
    public void RestartGameMusic()
    {
        menuMusic.Stop();
        gameMusic.Stop();
        gameMusic.Play();
    }
}

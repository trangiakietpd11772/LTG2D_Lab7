
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip ballPopSound;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    void Awake()
    {
        // Audio Source cho nhạc nền
        musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        // Audio Source cho hiệu ứng
        sfxSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.volume = sfxVolume;
    }

    void Start()
    {
        if (backgroundMusic != null)
        {
            musicSource.Play();
        }
    }

    public void PlayBallPop()
    {
        if (ballPopSound != null)
        {
            sfxSource.PlayOneShot(ballPopSound, sfxVolume);
        }
    }

    void Update()
    {
        // Cho phép chỉnh volume trực tiếp khi đang chạy
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;
    }
}

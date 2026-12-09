using Unity.VisualScripting;
using UnityEngine;

public class S_AudioManager : MonoBehaviour
{
    public static S_AudioManager Instance;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] sfxClip;
    [SerializeField] private AudioClip[] musicClip;
    [SerializeField] private AudioClip[] ambienceClip;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource ambienceAudioSource;

    private void Awake()
    {
        if (Instance != null)
        {
                return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        // Temporary test
        PlayMusicClip(0);
    }
    public void PlaySfxClip(int value)
    {
        if (value < 0 || value >= sfxClip.Length)
        {
            sfxAudioSource.Pause();
            return;
        }
        sfxAudioSource.clip = sfxClip[value];
        if (sfxAudioSource.isPlaying)
        {
            return;
        }        
        sfxAudioSource.Play();
    }

    //public void PlaySfxClip(AudioClip clip)
    //{
    //    if(clip != null)
    //    {
    //        sfxAudioSource.clip = clip;
    //        sfxAudioSource.Play();
    //    }
    //}

    public void PlayMusicClip(int value)
    {
        if(value < 0 || value >= musicClip.Length)
        {
            musicAudioSource.Pause();
            return;
        }
        musicAudioSource.clip = musicClip[value];
        musicAudioSource.Play();
    }
    public void PlayAmbienceClip(int value)
    {
        if (value < 0 || value >= ambienceClip.Length)
        {
            ambienceAudioSource.Pause();
            return;
        }
        ambienceAudioSource.clip = ambienceClip[value];
        ambienceAudioSource.Play();
    }

    public void PauseAmbienceClip()
    {
        ambienceAudioSource.Pause();
    }

    public void PauseMusicClip()
    {
        musicAudioSource.Pause();
    }

    public void ChangeSfxVolume(float value)
    {
        sfxAudioSource.volume += value;
    }
}

using UnityEngine;

public class S_AudioManager : MonoBehaviour
{
    public static S_AudioManager Instance;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] sfxClip;
    [SerializeField] private AudioClip[] musicClip;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource musicAudioSource;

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

    public void ChangeSfxVolume(float value)
    {
        sfxAudioSource.volume += value;
    }
}

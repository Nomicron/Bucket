using UnityEngine;

public class musicPlayerScript : ObjectiveMechanics
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 3.0f;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private musicDiskScript musicDisk;
    [SerializeField] private musicCrankScript musicCrank;

    void Update()
    {
        
    }

    private void OnMouseDown()
    {      
         ToggleMusic();      
    }

    void ToggleMusic()
    {
         GameObject soundController = GameObject.FindGameObjectWithTag("SoundController");
         AudioSource backgroundMusic = soundController.GetComponent<AudioSource>();

        if (soundController == null || backgroundMusic == null)
            return;
        
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            musicDisk.StopPlaying();
            if (soundController != null)
            {
                backgroundMusic.Play();
            }
        }
        else
        {
            audioSource.Play();
            musicDisk.StartPlaying();
            musicCrank.StartPlaying();
            Finish();
            if (soundController != null)
            {
                backgroundMusic.Pause();
            }
        }
    }
}

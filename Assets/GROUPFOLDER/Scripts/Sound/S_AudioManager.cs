using System.Collections;
using UnityEngine;

public class S_AudioManager : MonoBehaviour
{
    public static S_AudioManager Instance;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] sfxClip;
    [SerializeField] private AudioClip[] musicClip;
    [SerializeField] private AudioClip[] ambienceClip;

    [Header("Named Sound Effects")]
    [Tooltip("Plays when the player tries to open a locked door")]
    [SerializeField] private AudioClip doorLockedSound;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource ambienceAudioSource;

    [Header("Background Music Flow")]
    [Tooltip("Plays once when the scene starts")]
    [SerializeField] private AudioClip backgroundStart;
    [Tooltip("Seconds into the start track where the loop takes over. Background_start is a 3.06s intro followed by a copy of the loop (cut 19ms short), so switching here is seamless. 0 = play the whole start track.")]
    [SerializeField] private float backgroundStartLoopPoint = 3.0597f;
    [Tooltip("Volume of the start track compared to the other music (0.5 = half as loud)")]
    [Range(0f, 1f)]
    [SerializeField] private float backgroundStartVolume = 0.5f;
    [Tooltip("Loops forever after the start track")]
    [SerializeField] private AudioClip backgroundLoop;
    [Tooltip("Volume of the background loop compared to the other music (0.5 = half as loud)")]
    [Range(0f, 1f)]
    [SerializeField] private float backgroundLoopVolume = 1f;

    [Header("Long Background (after the short loop has repeated a few times)")]
    [Tooltip("Background_Long_track. Leave empty to only use the short loop.")]
    [SerializeField] private AudioClip backgroundLong;
    [Tooltip("How many times the short loop plays before switching to the long track")]
    [SerializeField] private int loopsBeforeLong = 3;
    [Tooltip("Volume of the long track compared to the other music. Can go above 1 (it's mixed about 9 dB quieter, so ~2.8 matches the short loop). The music AudioSource's own volume times this can't go above 1.")]
    [Range(0f, 4f)]
    [SerializeField] private float backgroundLongVolume = 1f;
    [Tooltip("Seconds of lead-in before bar 1 of the long track. It starts this early so its first bar lands exactly when the short loop ends.")]
    [SerializeField] private float backgroundLongLeadIn = 0.4104f;
    [Tooltip("Length of one pass of the long track from bar 1, in seconds (88 bars at 134 BPM = 157.612). 0 = play to the end of the file.")]
    [SerializeField] private float backgroundLongLength = 157.612f;
    [Tooltip("When clue music interrupts the long track, the long track fades out over this many seconds, then the clue music starts right away")]
    [SerializeField] private float longToCluesFadeTime = 1.5f;

    [Header("Clue Music (talking to people / finding evidence)")]
    [SerializeField] private AudioClip backgroundToClues;   // BACKGROUND-_CLUES[transition]
    [SerializeField] private AudioClip cluesLoop;           // CLUES_loop
    [SerializeField] private AudioClip cluesToBackground;   // CLUES-_BACKGROUND[transition]
    [Tooltip("How many times CLUES_loop repeats before going back to the background music")]
    [SerializeField] private int cluesLoopRepeats = 1;
    [Tooltip("Minimum seconds between two clue moments, so it doesn't trigger constantly")]
    [SerializeField] private float clueCooldown = 60f;
    [Tooltip("On: clue music starts when the current background loop finishes (smoothest). Off: it starts on the next bar line (faster).")]
    [SerializeField] private bool waitForLoopEnd = true;
    [Tooltip("Only used when Wait For Loop End is off. Length of one bar in seconds. The switch to clue music waits for the next bar so it stays in time. 0 = switch immediately.")]
    [SerializeField] private float barLength = 1.791f; // 14.33s loops = 8 bars

    // Two sources so the next clip can be scheduled to start exactly when the
    // current one ends (no gap or click between start -> loop -> transitions).
    private AudioSource[] musicSources;
    private int currentSource;
    private Coroutine musicRoutine;
    private Coroutine fadeRoutine;
    private bool clueRequested;
    private bool inClueMusic;
    private float lastClueTime = -9999f;
    private float musicVolume; // the music source's normal volume from the Inspector

    private const double ScheduleAhead = 1.0; // seconds of headroom to schedule the next clip

    private void Awake()
    {
        if (Instance != null)
        {
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);

        // Make a second music source with the same settings (volume, mixer group...)
        AudioSource second = musicAudioSource.gameObject.AddComponent<AudioSource>();
        second.outputAudioMixerGroup = musicAudioSource.outputAudioMixerGroup;
        second.volume = musicAudioSource.volume;
        second.pitch = musicAudioSource.pitch;
        second.spatialBlend = musicAudioSource.spatialBlend;
        second.priority = musicAudioSource.priority;
        second.playOnAwake = false;
        musicAudioSource.playOnAwake = false;
        musicAudioSource.loop = false;
        second.loop = false;
        musicSources = new[] { musicAudioSource, second };
        musicVolume = musicAudioSource.volume;
    }

    private void Start()
    {
        if (Instance != this) return;
        StartBackgroundMusic();
    }

    // ---------------- Background music ----------------

    // Background_start intro, short loop a few times, then the long track on repeat
    public void StartBackgroundMusic()
    {
        StartMusicFlow(playIntro: true);
    }

    // Continue the background music without the intro (e.g. after the record player stops)
    public void ResumeBackgroundMusic()
    {
        StartMusicFlow(playIntro: false);
    }

    // Call when the player discovers something (new statement, evidence, connection).
    // Plays the clue transition -> clue loop -> back to background, at most once per cooldown.
    public void PlayClueMusic()
    {
        if (musicRoutine == null || inClueMusic) return;
        if (Time.time - lastClueTime < clueCooldown) return;
        if (backgroundToClues == null || cluesLoop == null || cluesToBackground == null) return;

        clueRequested = true;
    }

    private void StartMusicFlow(bool playIntro)
    {
        StopMusicFlow();
        if (backgroundLoop == null)
        {
            Debug.LogWarning("[S_AudioManager] No Background Loop clip assigned.");
            return;
        }
        musicRoutine = StartCoroutine(MusicFlow(playIntro));
    }

    private void StopMusicFlow()
    {
        if (musicRoutine != null)
        {
            StopCoroutine(musicRoutine);
            musicRoutine = null;
        }
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }
        clueRequested = false;
        inClueMusic = false;
        if (musicSources != null)
            foreach (AudioSource s in musicSources) s.Stop();
    }

    private IEnumerator MusicFlow(bool playIntro)
    {
        double next = AudioSettings.dspTime + 0.1;

        if (playIntro && backgroundStart != null)
        {
            double introStart = next;
            next = Schedule(backgroundStart, introStart, backgroundStartVolume);

            // Hand over to the loop right after the intro instead of at the (clipped) end of the file
            if (backgroundStartLoopPoint > 0f && introStart + backgroundStartLoopPoint < next)
            {
                next = introStart + backgroundStartLoopPoint;
                musicSources[currentSource].SetScheduledEndTime(next);
            }
            yield return WaitUntilAlmost(next);
        }

        int shortLoopsPlayed = 0;
        while (true)
        {
            double loopStart = next; // bar 1 of this section
            bool playingLong = backgroundLong != null && loopsBeforeLong > 0 && shortLoopsPlayed >= loopsBeforeLong;

            if (playingLong)
            {
                // Start the file a little early so its lead-in plays before bar 1
                double fileEnd = Schedule(backgroundLong, loopStart - backgroundLongLeadIn, backgroundLongVolume);
                next = fileEnd;
                if (backgroundLongLength > 0f && loopStart + backgroundLongLength < fileEnd)
                {
                    next = loopStart + backgroundLongLength;
                    musicSources[currentSource].SetScheduledEndTime(next);
                }
            }
            else
            {
                next = Schedule(backgroundLoop, loopStart, backgroundLoopVolume);
                shortLoopsPlayed++;
            }

            // Let the loop play, watching for a clue moment
            while (AudioSettings.dspTime < next - ScheduleAhead)
            {
                if (clueRequested && AudioSettings.dspTime >= loopStart)
                {
                    clueRequested = false;
                    inClueMusic = true;

                    // Short loop: go into the clue music when the loop ends, or cut on the next bar line.
                    // Long track: fade it out, then start the clue music straight away.
                    double cut;
                    if (playingLong)
                    {
                        cut = AudioSettings.dspTime + 0.05 + Mathf.Max(0f, longToCluesFadeTime);
                        fadeRoutine = StartCoroutine(FadeOut(musicSources[currentSource], cut));
                    }
                    else
                    {
                        cut = waitForLoopEnd ? next : NextBarLine(loopStart);
                    }
                    shortLoopsPlayed = 0; // after the clue music, start over with the short loop
                    if (cut < next)
                    {
                        musicSources[currentSource].SetScheduledEndTime(cut);
                        next = cut;
                    }

                    next = Schedule(backgroundToClues, next);
                    for (int i = 0; i < Mathf.Max(1, cluesLoopRepeats); i++)
                    {
                        yield return WaitUntilAlmost(next);
                        next = Schedule(cluesLoop, next);
                    }
                    yield return WaitUntilAlmost(next);
                    next = Schedule(cluesToBackground, next);

                    lastClueTime = Time.time;
                    inClueMusic = false;
                    break; // restart the background loop right after the transition
                }
                yield return null;
            }

            yield return WaitUntilAlmost(next);
        }
    }

    // Plays the clip at an exact time on the free source; returns when it will end
    private double Schedule(AudioClip clip, double startTime, float volumeScale = 1f)
    {
        currentSource = 1 - currentSource;
        AudioSource source = musicSources[currentSource];
        source.clip = clip;
        source.volume = musicVolume * volumeScale;
        source.loop = false;
        source.PlayScheduled(startTime);
        return startTime + (double)clip.samples / clip.frequency;
    }

    // Lowers a source's volume to 0, reaching silence exactly at endTime (dsp time)
    private IEnumerator FadeOut(AudioSource source, double endTime)
    {
        float startVolume = source.volume;
        double startTime = AudioSettings.dspTime;
        double duration = endTime - startTime;
        while (AudioSettings.dspTime < endTime)
        {
            float t = (float)((AudioSettings.dspTime - startTime) / duration);
            source.volume = startVolume * (1f - Mathf.Clamp01(t));
            yield return null;
        }
        source.volume = 0f;
    }

    private IEnumerator WaitUntilAlmost(double time)
    {
        while (AudioSettings.dspTime < time - ScheduleAhead)
            yield return null;
    }

    private double NextBarLine(double clipStart)
    {
        double now = AudioSettings.dspTime + 0.05; // small margin so the cut is always in the future
        if (barLength <= 0f) return now;
        double barsPlayed = System.Math.Ceiling((now - clipStart) / barLength);
        return clipStart + barsPlayed * barLength;
    }

    // ---------------- Old API (still used by other scripts) ----------------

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

    public void PlayDoorLockedSound()
    {
        PlaySfxOneShot(doorLockedSound);
    }

    // Plays a sound effect on top of whatever else is playing (doesn't cut other sfx off)
    public void PlaySfxOneShot(AudioClip clip)
    {
        if (clip != null)
            sfxAudioSource.PlayOneShot(clip);
    }

    // Plays one clip from the musicClip list (stops the background flow)
    public void PlayMusicClip(int value)
    {
        StopMusicFlow();
        if (value < 0 || value >= musicClip.Length)
        {
            return;
        }
        musicAudioSource.clip = musicClip[value];
        musicAudioSource.volume = musicVolume;
        musicAudioSource.loop = true;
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

    // Stops all background music (e.g. while the record player plays)
    public void PauseMusicClip()
    {
        StopMusicFlow();
        musicAudioSource.loop = false;
    }

    public void ChangeSfxVolume(float value)
    {
        sfxAudioSource.volume += value;
    }
}

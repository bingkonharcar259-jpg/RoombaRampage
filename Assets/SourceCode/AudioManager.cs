using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    private const int SampleRate = 22050;
    private const float ElectricSoundVolumeScale = 0.65f;
    private const string MasterKey = "Audio_Master";
    private const string MusicKey = "Audio_Music";
    private const string SfxKey = "Audio_SFX";

    private static AudioManager instance;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource movementSource;
    private AudioSource electricSource;
    private AudioClip menuMusicClip;
    private AudioClip gameplayMusicClip;
    private AudioClip movementClip;
    private AudioClip electricLoopClip;
    private AudioClip buttonClickClip;
    private AudioClip buttonHoverClip;
    private AudioClip wallHitClip;
    private AudioClip frictionMatClip;
    private AudioClip fanWindClip;
    private AudioClip ventClip;
    private AudioClip bouncePadClip;
    private AudioClip electricZapClip;
    private AudioClip vaseHitClip;
    private AudioClip pickupClip;
    private AudioClip winClip;
    private AudioClip loseClip;
    private Coroutine musicTransition;
    private float musicFade = 1f;

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    public static AudioManager EnsureInstance()
    {
        if (instance != null)
            return instance;

        GameObject audioObject = new GameObject("AudioManager");
        return audioObject.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        LoadVolumes();
        CreateAudioSources();
        CreateAudioClips();
        StartBackgroundMusic();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this)
            instance = null;
    }

    private void CreateAudioSources()
    {
        musicSource = CreateSource(true);
        sfxSource = CreateSource(false);
        movementSource = CreateSource(false);
        electricSource = CreateSource(true);

        musicSource.volume = MusicVolume;
        sfxSource.volume = SfxVolume;
        movementSource.volume = SfxVolume * 0.3f;
        electricSource.volume = SfxVolume * ElectricSoundVolumeScale;
    }

    private AudioSource CreateSource(bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        return source;
    }

    private void CreateAudioClips()
    {
        movementClip = Resources.Load<AudioClip>("RobotWalkStep");
        if (movementClip == null)
            Debug.LogError("AudioManager: Could not load Resources/RobotWalkStep.mp3.");

        electricLoopClip = Resources.Load<AudioClip>("mixkit-small-electric-glitch-2595");
        if (electricLoopClip == null)
            Debug.LogError("AudioManager: Could not load Resources/mixkit-small-electric-glitch-2595.wav.");
        buttonClickClip = CreateEffectClip("UI click", 760f, 540f, 0.09f, 0f);
        buttonHoverClip = CreateEffectClip("UI hover", 950f, 1120f, 0.055f, 0f);
        wallHitClip = CreateEffectClip("Wall collision", 145f, 58f, 0.22f, 0.28f);
        frictionMatClip = CreateEffectClip("Friction mat", 310f, 185f, 0.32f, 0.12f);
        fanWindClip = CreateEffectClip("Fan wind", 420f, 155f, 0.55f, 0.72f);
        ventClip = CreateEffectClip("Vent teleport", 300f, 85f, 0.65f, 0.82f);
        bouncePadClip = CreateEffectClip("Bounce pad", 520f, 130f, 0.28f, 0.24f);
        electricZapClip = CreateEffectClip("Electric zap", 880f, 190f, 0.42f, 0.35f);
        vaseHitClip = Resources.Load<AudioClip>("VaseBreak");
        if (vaseHitClip == null)
            Debug.LogError("AudioManager: Could not load Resources/VaseBreak.mp3.");

        pickupClip = CreateSequenceClip("Pickup chime", new[] { 659f, 880f }, 0.2f);
        winClip = CreateSequenceClip("Victory", new[] { 523f, 659f, 784f, 1047f }, 0.9f);
        loseClip = CreateSequenceClip("Defeat", new[] { 440f, 349f, 294f, 220f }, 1.05f);

        menuMusicClip = CreateMenuMusicClip();
        gameplayMusicClip = CreateMusicClip();
        electricSource.clip = electricLoopClip;
    }

    private void StartBackgroundMusic()
    {
        if (musicSource == null)
            return;

        musicSource.clip = IsGameplayScene(SceneManager.GetActiveScene())
            ? gameplayMusicClip
            : menuMusicClip;
        musicSource.volume = MusicVolume;
        if (musicSource.clip != null && !musicSource.isPlaying)
            musicSource.Play();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip nextClip = IsGameplayScene(scene) ? gameplayMusicClip : menuMusicClip;
        if (musicSource == null || nextClip == null)
            return;

        if (musicSource.clip == nextClip && musicTransition == null)
        {
            if (!musicSource.isPlaying)
                musicSource.Play();
            return;
        }

        if (musicTransition != null)
            StopCoroutine(musicTransition);
        musicTransition = StartCoroutine(CrossfadeMusic(nextClip));
    }

    private IEnumerator CrossfadeMusic(AudioClip nextClip)
    {
        const float fadeDuration = 0.45f;
        float startingFade = musicFade;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            musicFade = Mathf.Lerp(startingFade, 0f, Mathf.Clamp01(elapsed / fadeDuration));
            musicSource.volume = MusicVolume * musicFade;
            yield return null;
        }

        musicFade = 0f;
        musicSource.volume = 0f;
        musicSource.Stop();
        musicSource.clip = nextClip;
        musicSource.Play();

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            musicFade = Mathf.Clamp01(elapsed / fadeDuration);
            musicSource.volume = MusicVolume * musicFade;
            yield return null;
        }

        musicFade = 1f;
        musicSource.volume = MusicVolume;
        musicTransition = null;
    }

    private static bool IsGameplayScene(Scene scene)
    {
        GameObject[] rootObjects = scene.GetRootGameObjects();
        for (int i = 0; i < rootObjects.Length; i++)
        {
            if (rootObjects[i].GetComponentInChildren<GameManager>(true) != null)
                return true;
        }

        return false;
    }

    private void LoadVolumes()
    {
        MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, 1f));
        MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 0.65f));
        SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 0.8f));
        AudioListener.volume = MasterVolume;
    }

    public void SetVolumes(float master, float music, float sfx)
    {
        MasterVolume = Mathf.Clamp01(master);
        MusicVolume = Mathf.Clamp01(music);
        SfxVolume = Mathf.Clamp01(sfx);

        AudioListener.volume = MasterVolume;
        if (musicSource != null)
            musicSource.volume = MusicVolume * musicFade;
        if (sfxSource != null)
            sfxSource.volume = SfxVolume;
        if (movementSource != null)
            movementSource.volume = SfxVolume * 0.3f;
        if (electricSource != null)
            electricSource.volume = SfxVolume * ElectricSoundVolumeScale;

        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
        PlayerPrefs.Save();
    }

    public static void PlayUiClick()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.buttonClickClip);
    }

    public static void PlayUiHover()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.buttonHoverClip);
    }

    public static void PlayWallHit()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.wallHitClip);
    }

    public static void PlayFrictionMat()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.frictionMatClip);
    }

    public static void PlayFanWind()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.fanWindClip);
    }

    public static void PlayVent()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.ventClip);
    }

    public static void PlayBouncePad()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.bouncePadClip);
    }

    public static void PlayElectricZap()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.electricZapClip);
    }

    public static void PlayVaseHit()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.vaseHitClip);
    }

    public static void PlayPickup()
    {
        AudioManager audio = EnsureInstance();
        PlaySfxClip(audio.pickupClip, 0.65f);
    }

    public static void PlayWin()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.winClip);
    }

    public static void PlayLose()
    {
        AudioManager audio = EnsureInstance();
        audio.PlayEffect(audio.loseClip);
    }

    public static void PlaySfxClip(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
            return;

        AudioManager audio = EnsureInstance();
        if (audio.sfxSource != null)
            audio.sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public static void PlayVacuumStep()
    {
        AudioManager audio = EnsureInstance();
        if (audio.movementSource == null || audio.movementClip == null)
            return;

        audio.movementSource.PlayOneShot(audio.movementClip);
    }

    public static void SetElectricState(bool active)
    {
        AudioManager audio = EnsureInstance();
        if (audio.electricSource == null || audio.electricLoopClip == null)
            return;

        if (active && !audio.electricSource.isPlaying)
            audio.electricSource.Play();
        else if (!active && audio.electricSource.isPlaying)
            audio.electricSource.Stop();
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }

    private static AudioClip CreateEffectClip(
        string clipName,
        float startFrequency,
        float endFrequency,
        float duration,
        float noiseAmount,
        bool loop = false)
    {
        int sampleCount = Mathf.Max(1, Mathf.CeilToInt(SampleRate * duration));
        float[] samples = new float[sampleCount];
        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, t);
            phase += 2f * Mathf.PI * frequency / SampleRate;
            float envelope = loop ? 0.65f : Mathf.Pow(1f - t, 1.5f) * Mathf.Min(1f, t * 35f);
            float noise = Mathf.Sin((i + 1) * 12.9898f) * Mathf.Cos((i + 1) * 78.233f);
            float tone = Mathf.Sin(phase) + 0.24f * Mathf.Sin(phase * 2f);
            samples[i] = Mathf.Clamp((tone * (1f - noiseAmount) + noise * noiseAmount) * envelope * 0.45f, -1f, 1f);
        }

        return CreateClip(clipName, samples);
    }

    private static AudioClip CreateSequenceClip(string clipName, float[] frequencies, float duration)
    {
        int sampleCount = Mathf.Max(1, Mathf.CeilToInt(SampleRate * duration));
        float[] samples = new float[sampleCount];
        int notes = frequencies.Length;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            int note = Mathf.Min(notes - 1, Mathf.FloorToInt(t * notes));
            float noteT = t * notes - note;
            float envelope = Mathf.Min(1f, noteT * 18f) * Mathf.Pow(1f - noteT, 0.45f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequencies[note] * i / SampleRate) * envelope * 0.34f;
        }

        return CreateClip(clipName, samples);
    }

    private static AudioClip CreateMusicClip()
    {
        const float duration = 12f;
        int sampleCount = Mathf.CeilToInt(SampleRate * duration);
        float[] samples = new float[sampleCount];
        float[] roots = { 110f, 130.81f, 146.83f, 98f };
        float[] melody = { 440f, 523.25f, 392f, 349.23f, 392f, 329.63f, 293.66f, 349.23f };

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / SampleRate;
            float section = time / 3f;
            int chord = Mathf.Min(3, Mathf.FloorToInt(section));
            float root = roots[chord];
            float pad = Mathf.Sin(2f * Mathf.PI * root * time) * 0.34f +
                Mathf.Sin(2f * Mathf.PI * root * 1.5f * time) * 0.18f +
                Mathf.Sin(2f * Mathf.PI * root * 2f * time) * 0.11f;

            int beat = Mathf.FloorToInt(time * 2f);
            float beatTime = time * 2f - beat;
            float note = melody[beat % melody.Length];
            float noteEnvelope = Mathf.Pow(1f - beatTime, 2f) * 0.17f;
            float melodyTone = Mathf.Sin(2f * Mathf.PI * note * time) * noteEnvelope;
            float slowPulse = 0.72f + 0.28f * Mathf.Sin(2f * Mathf.PI * time / 6f);
            samples[i] = (pad + melodyTone) * slowPulse;
        }

        int fadeSamples = Mathf.CeilToInt(SampleRate * 0.04f);
        for (int i = 0; i < fadeSamples; i++)
        {
            float fade = (float)i / fadeSamples;
            samples[i] *= fade;
            samples[sampleCount - 1 - i] *= fade;
        }

        return CreateClip("Background music", samples);
    }

    private static AudioClip CreateMenuMusicClip()
    {
        const float beatDuration = 0.5f;
        const int beatsPerLoop = 16;
        const float duration = beatDuration * beatsPerLoop;
        int sampleCount = Mathf.CeilToInt(SampleRate * duration);
        float[] samples = new float[sampleCount];
        float[] roots = { 130.81f, 110f, 174.61f, 196f };
        float[] thirdRatios = { 1.25f, 1.2f, 1.25f, 1.25f };
        float[] melody =
        {
            523.25f, 659.25f, 783.99f, 659.25f,
            587.33f, 698.46f, 659.25f, 523.25f,
            440f, 523.25f, 659.25f, 783.99f,
            698.46f, 659.25f, 587.33f, 523.25f
        };

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / SampleRate;
            int beatIndex = Mathf.FloorToInt(time / beatDuration);
            int chord = (beatIndex / 4) % roots.Length;
            float beatTime = time - beatIndex * beatDuration;
            float root = roots[chord];

            float pad = Mathf.Sin(2f * Mathf.PI * root * 2f * time) * 0.045f +
                Mathf.Sin(2f * Mathf.PI * root * 2f * thirdRatios[chord] * time) * 0.035f +
                Mathf.Sin(2f * Mathf.PI * root * 3f * time) * 0.025f;
            float bass = Mathf.Sin(2f * Mathf.PI * root * 0.5f * time) *
                (0.1f + 0.025f * Mathf.Sin(2f * Mathf.PI * time * 2f));

            int eighthNote = Mathf.FloorToInt(time / (beatDuration * 0.5f));
            float noteTime = time - eighthNote * beatDuration * 0.5f;
            float noteEnvelope = Mathf.Min(1f, noteTime * 45f) * Mathf.Pow(
                1f - noteTime / (beatDuration * 0.5f),
                1.5f);
            float lead = Mathf.Sin(
                2f * Mathf.PI * melody[eighthNote % melody.Length] * noteTime) *
                noteEnvelope * 0.12f;

            float kick = 0f;
            if (beatIndex % 4 == 0 || beatIndex % 4 == 2)
            {
                float kickFrequency = Mathf.Lerp(92f, 48f, beatTime / beatDuration);
                kick = Mathf.Sin(2f * Mathf.PI * kickFrequency * beatTime) *
                    Mathf.Exp(-beatTime * 9f) * 0.12f;
            }

            float noise = Mathf.Sin((i + 1) * 12.9898f) * Mathf.Cos((i + 1) * 78.233f);
            float snare = beatIndex % 4 == 1 || beatIndex % 4 == 3
                ? noise * Mathf.Exp(-beatTime * 24f) * 0.028f
                : 0f;
            float hiHat = eighthNote % 2 == 1
                ? noise * Mathf.Exp(-noteTime * 65f) * 0.018f
                : 0f;

            samples[i] = Mathf.Clamp((pad + bass + lead + kick + snare + hiHat) * 0.72f, -0.8f, 0.8f);
        }

        int fadeSamples = Mathf.CeilToInt(SampleRate * 0.04f);
        for (int i = 0; i < fadeSamples; i++)
        {
            float fade = (float)i / fadeSamples;
            samples[i] *= fade;
            samples[sampleCount - 1 - i] *= fade;
        }

        return CreateClip("Main menu music", samples);
    }

    private static AudioClip CreateClip(string clipName, float[] samples)
    {
        AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}

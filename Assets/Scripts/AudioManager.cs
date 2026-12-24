
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Interface")]
    [SerializeField] private AudioClip panelOpen;
    [SerializeField] private AudioClip panelClose;
    [SerializeField] private AudioClip select;
    [SerializeField] private AudioClip hover;

    [Header("Gameplay")]
    [SerializeField] private AudioClip creatureScan;
    [SerializeField] private AudioClip gameStart;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip footstep;

    [Header("Ambience")]
    [SerializeField] private AudioClip ambience;
    [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.15f;
    [SerializeField] private float fadeInDuration = 2f;
    [SerializeField] private float fadeOutDuration = 2f;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float masterVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float footstepVolume = 0.25f;

    private AudioSource audioSource;
    private AudioSource ambienceSource;
    private Coroutine ambienceFadeCoroutine;

    private float TargetAmbienceVolume =>
        masterVolume * ambienceVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        AudioSource[] sources = GetComponents<AudioSource>();

        if (sources.Length > 0)
            audioSource = sources[0];
        else
            audioSource = gameObject.AddComponent<AudioSource>();

        if (sources.Length > 1)
            ambienceSource = sources[1];
        else
            ambienceSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.volume = masterVolume;
        audioSource.spatialBlend = 0f;

        ambienceSource.playOnAwake = false;
        ambienceSource.loop = true;
        ambienceSource.spatialBlend = 0f;
        ambienceSource.volume = 0f;

        if (ambience != null)
        {
            ambienceSource.clip = ambience;
            ambienceSource.Play();

            ambienceFadeCoroutine = StartCoroutine(
                FadeAmbience(TargetAmbienceVolume, fadeInDuration)
            );
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }

    private IEnumerator FadeAmbience(float targetVolume, float duration)
    {
        float startVolume = ambienceSource.volume;

        if (duration <= 0f)
        {
            ambienceSource.volume = targetVolume;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            ambienceSource.volume = Mathf.Lerp(
                startVolume,
                targetVolume,
                elapsed / duration
            );

            yield return null;
        }

        ambienceSource.volume = targetVolume;

        if (targetVolume <= 0f)
            ambienceSource.Stop();

        ambienceFadeCoroutine = null;
    }

    private void FadeOutAmbience()
    {
        if (ambienceFadeCoroutine != null)
            StopCoroutine(ambienceFadeCoroutine);

        ambienceFadeCoroutine = StartCoroutine(
            FadeAmbience(0f, fadeOutDuration)
        );
    }

    public void PlayPanelOpen() => Play(panelOpen);
    public void PlayPanelClose() => Play(panelClose);
    public void PlaySelect() => Play(select);
    public void PlayHover() => Play(hover);
    public void PlayGameStart() => Play(gameStart);
    public void PlayCreatureCollected() => Play(creatureScan);

    public void PlayVictory()
    {
        Play(victory);
        FadeOutAmbience();
    }

    public void PlayFootstep()
    {
        if (footstep != null)
            audioSource.PlayOneShot(footstep, footstepVolume);
    }
}

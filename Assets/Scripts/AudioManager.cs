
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
    [SerializeField] private AudioClip scanComplete;
    [SerializeField] private AudioClip gameStart;
    [SerializeField] private AudioClip victory;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float masterVolume = 0.7f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.volume = masterVolume;
        audioSource.spatialBlend = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Play(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    public void PlayPanelOpen() => Play(panelOpen);
    public void PlayPanelClose() => Play(panelClose);
    public void PlaySelect() => Play(select);
    public void PlayHover() => Play(hover);
    public void PlayGameStart() => Play(gameStart);
    public void PlayVictory() => Play(victory);

    public void PlayCreatureCollected()
    {
        if (creatureScan == null)
            return;

        Play(creatureScan);

        if (scanComplete != null)
            StartCoroutine(PlayScanComplete());
    }

    private IEnumerator PlayScanComplete()
    {
        yield return new WaitForSeconds(0.65f);
        Play(scanComplete);
    }
}

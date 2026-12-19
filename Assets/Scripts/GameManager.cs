
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.Scripting.LifecycleManagement;

[NoAutoStaticsCleanup]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text counterText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private PlayerController playerController;

    private int collected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        collected = 0;

        UpdateCounter();

        winPanel.SetActive(false);
        startPanel.SetActive(true);
        playerController.enabled = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        playerController.enabled = true;
    }

    public void CollectCreature()
    {
        collected++;
        UpdateCounter();

        if (collected >= 5)
            winPanel.SetActive(true);
    }

    private void UpdateCounter()
    {
        counterText.text = $"BEASTS: {collected}/5";
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}

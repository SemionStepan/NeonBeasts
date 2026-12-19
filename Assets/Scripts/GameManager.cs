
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
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void CollectCreature()
    {
        collected++;
        UpdateCounter();

        if (collected >= 5)
        {
            winPanel.SetActive(true);
            Debug.Log("YOU WIN!");
        }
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

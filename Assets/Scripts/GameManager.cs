
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.Scripting.LifecycleManagement;

[NoAutoStaticsCleanup]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private const int CreatureCount = 5;
    private const string SaveKeyPrefix = "NeonBeasts_Creature_";

    [SerializeField] private TMP_Text counterText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private PlayerController playerController;

    private bool[] collectedCreatures = new bool[CreatureCount];
    private int collected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadCollection();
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

        AudioManager.Instance?.PlayGameStart();
    }

    public void CollectCreature(int creatureId)
    {
        if (creatureId < 0 || creatureId >= CreatureCount)
        {
            Debug.LogError($"Invalid creature ID: {creatureId}");
            return;
        }

        if (collectedCreatures[creatureId])
            return;

        collectedCreatures[creatureId] = true;
        collected++;

        PlayerPrefs.SetInt(SaveKeyPrefix + creatureId, 1);
        PlayerPrefs.Save();

        UpdateCounter();

        if (collected >= CreatureCount)
        {
            winPanel.SetActive(true);
            AudioManager.Instance?.PlayVictory();
        }
    }

    public bool IsCreatureCollected(int creatureId)
    {
        if (creatureId < 0 || creatureId >= CreatureCount)
            return false;

        return collectedCreatures[creatureId];
    }

    public int GetCollectedCount()
    {
        return collected;
    }

    private void LoadCollection()
    {
        collected = 0;

        for (int i = 0; i < CreatureCount; i++)
        {
            collectedCreatures[i] =
                PlayerPrefs.GetInt(SaveKeyPrefix + i, 0) == 1;

            if (collectedCreatures[i])
                collected++;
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

    [ContextMenu("Reset Creature Collection")]
    private void ResetCreatureCollection()
    {
        for (int i = 0; i < CreatureCount; i++)
        {
            PlayerPrefs.DeleteKey(SaveKeyPrefix + i);
        }

        PlayerPrefs.Save();

        Debug.Log("Creature collection reset!");
    }
}

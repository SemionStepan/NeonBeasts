
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text counterText;
    [SerializeField] private GameObject winPanel;

    private int collected;

    private void Awake()
    {
        Instance = this;

        collected = 0;
        UpdateCounter();

        winPanel.SetActive(false);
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
        counterText.text = $"CREATURES: {collected}/5";
    }
}

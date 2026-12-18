
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int collected;

    private void Awake()
    {
        Instance = this;
    }

    public void CollectCreature()
    {
        collected++;
        Debug.Log($"Collected: {collected}/5");

        if (collected >= 5)
            Debug.Log("YOU WIN!");
    }
}

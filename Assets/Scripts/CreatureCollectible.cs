
using UnityEngine;

public class CreatureCollectible : MonoBehaviour
{
    private bool playerNearby;
    private bool collected;

    private void Update()
    {
        if (collected || !playerNearby)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            collected = true;
            GameManager.Instance.CollectCreature();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }
}

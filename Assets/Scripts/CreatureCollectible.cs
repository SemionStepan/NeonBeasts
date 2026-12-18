
using UnityEngine;

public class CreatureCollectible : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        if (!Input.GetKeyDown(KeyCode.E))
            return;

        collected = true;
        GameManager.Instance.CollectCreature();
        Destroy(gameObject);
    }
}


using UnityEngine;
using TMPro;

public class CreatureCollectible : MonoBehaviour
{
    [SerializeField] private TMP_Text interactionText;

    private bool playerNearby;
    private bool collected;

    private void Start()
    {
        interactionText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (collected || !playerNearby)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            collected = true;
            interactionText.gameObject.SetActive(false);

            GameManager.Instance.CollectCreature();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            interactionText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            interactionText.gameObject.SetActive(false);
        }
    }
}

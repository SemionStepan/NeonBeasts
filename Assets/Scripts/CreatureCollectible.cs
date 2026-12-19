
using UnityEngine;
using TMPro;

public class CreatureCollectible : MonoBehaviour
{
    private bool playerNearby;
    private bool collected;

    private TMP_Text interactionText;

    private void Start()
    {
        interactionText = GameObject.Find("InteractionText")
            .GetComponent<TMP_Text>();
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

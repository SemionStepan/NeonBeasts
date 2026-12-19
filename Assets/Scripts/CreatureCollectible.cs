
using UnityEngine;
using TMPro;

public class CreatureCollectible : MonoBehaviour
{
    [SerializeField] private TMP_Text interactionText;
    [SerializeField] private float rotationSpeed = 70f;
    [SerializeField] private float floatAmplitude = 0.25f;
    [SerializeField] private float floatFrequency = 2f;

    private bool playerNearby;
    private bool collected;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
        interactionText.gameObject.SetActive(false);
    }

    private void Update()
    {
        AnimateCreature();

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

    private void AnimateCreature()
    {
        float offset = Mathf.Sin(Time.time * floatFrequency)
                       * floatAmplitude;

        transform.position = startPosition + Vector3.up * offset;

        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime
        );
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

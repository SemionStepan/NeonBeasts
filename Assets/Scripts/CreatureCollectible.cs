
using UnityEngine;
using TMPro;

public class CreatureCollectible : MonoBehaviour
{
    [Header("Creature")]
    [SerializeField, Range(0, 4)]
    private int creatureId;

    [Header("Interaction")]
    [SerializeField] private TMP_Text interactionText;

    [Header("Animation")]
    [SerializeField] private float rotationSpeed = 70f;
    [SerializeField] private float floatAmplitude = 0.25f;
    [SerializeField] private float floatFrequency = 2f;

    private bool playerNearby;
    private bool collected;
    private Vector3 startPosition;

    private void Start()
    {
        if (GameManager.Instance.IsCreatureCollected(creatureId))
        {
            Destroy(gameObject);
            return;
        }

        startPosition = transform.position;

        if (interactionText != null)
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

            if (interactionText != null)
                interactionText.gameObject.SetActive(false);

            AudioManager.Instance?.PlayCreatureCollected();

            GameManager.Instance.CollectCreature(creatureId);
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
        if (!other.CompareTag("Player"))
            return;

        playerNearby = true;

        if (interactionText != null)
            interactionText.gameObject.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;

        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
}

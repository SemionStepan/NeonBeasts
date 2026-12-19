
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectionUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject collectionPanel;

    [Header("Main Buttons")]
    [SerializeField] private Button collectionButton;
    [SerializeField] private Button closeButton;

    [Header("Creature Slots")]
    [SerializeField] private Button[] creatureSlots = new Button[5];

    [Header("Preview")]
    [SerializeField] private TMP_Text previewText;

    private readonly string[] creatureNames =
    {
        "DRAGON",
        "BEAST 2",
        "BEAST 3",
        "BEAST 4",
        "BEAST 5"
    };

    private void Awake()
    {
        collectionButton.onClick.AddListener(OpenCollection);
        closeButton.onClick.AddListener(CloseCollection);

        for (int i = 0; i < creatureSlots.Length; i++)
        {
            int creatureId = i;

            creatureSlots[i].onClick.AddListener(
                () => SelectCreature(creatureId)
            );
        }

        collectionPanel.SetActive(false);
    }

    private void OpenCollection()
    {
        collectionButton.gameObject.SetActive(false);
        collectionPanel.SetActive(true);

        RefreshCollection();
    }

    private void CloseCollection()
    {
        collectionPanel.SetActive(false);
        collectionButton.gameObject.SetActive(true);
    }

    private void RefreshCollection()
    {
        for (int i = 0; i < creatureSlots.Length; i++)
        {
            bool isCollected =
                GameManager.Instance.IsCreatureCollected(i);

            TMP_Text slotText =
                creatureSlots[i].GetComponentInChildren<TMP_Text>();

            if (isCollected)
            {
                slotText.text = creatureNames[i] + "\nFOUND";
                creatureSlots[i].interactable = true;
            }
            else
            {
                slotText.text = "???\nNOT FOUND";
                creatureSlots[i].interactable = false;
            }
        }

        previewText.text = "SELECT A BEAST";
    }

    private void SelectCreature(int creatureId)
    {
        if (!GameManager.Instance.IsCreatureCollected(creatureId))
            return;

        previewText.text =
            creatureNames[creatureId] + "\n\n3D PREVIEW COMING SOON";
    }
}

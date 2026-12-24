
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
    [SerializeField] private GameObject previewDragon;

    private readonly string[] creatureNames =
    {
        "DRAGON", "BEAST 2", "BEAST 3", "BEAST 4", "BEAST 5"
    };

    private readonly Color discoveredColor = new Color32(18, 59, 80, 255);
    private readonly Color lockedColor = new Color32(20, 25, 38, 255);
    private readonly Color selectedColor = new Color32(0, 170, 210, 255);

    private int selectedCreature = -1;

    private void Awake()
    {
        Debug.Log("CollectionUI: Awake");

        collectionButton.onClick.AddListener(OpenCollection);
        closeButton.onClick.AddListener(CloseCollection);

        for (int i = 0; i < creatureSlots.Length; i++)
        {
            int creatureId = i;
            creatureSlots[i].onClick.AddListener(() => SelectCreature(creatureId));
        }

        collectionPanel.SetActive(false);
        previewDragon.SetActive(false);
    }

    private void OpenCollection()
    {
        Debug.Log("CollectionUI: OpenCollection");

        collectionButton.gameObject.SetActive(false);
        collectionPanel.SetActive(true);

        RefreshCollection();
    }

    private void CloseCollection()
    {
        collectionPanel.SetActive(false);
        collectionButton.gameObject.SetActive(true);
        previewDragon.SetActive(false);
    }

    private void RefreshCollection()
    {
        Debug.Log("CollectionUI: RefreshCollection");

        selectedCreature = -1;
        previewDragon.SetActive(false);

        for (int i = 0; i < creatureSlots.Length; i++)
        {
            bool isCollected = GameManager.Instance.IsCreatureCollected(i);
            TMP_Text slotText = creatureSlots[i].GetComponentInChildren<TMP_Text>();

            if (isCollected)
            {
                slotText.text = creatureNames[i] + "\nDISCOVERED";
                creatureSlots[i].interactable = true;
                creatureSlots[i].image.color = discoveredColor;
            }
            else
            {
                slotText.text = "???\nUNKNOWN";
                creatureSlots[i].interactable = false;
                creatureSlots[i].image.color = lockedColor;
            }

            ColorBlock colors = creatureSlots[i].colors;
            colors.normalColor = creatureSlots[i].image.color;
            colors.highlightedColor = selectedColor;
            colors.pressedColor = selectedColor;
            creatureSlots[i].colors = colors;
        }

        if (previewText == null)
        {
            Debug.LogError("CollectionUI: Preview Text is NOT assigned!");
            return;
        }

        previewText.text = "SELECT A BEAST";
        previewText.gameObject.SetActive(true);

        Debug.Log("CollectionUI: Preview text updated");
    }


    private void SelectCreature(int creatureId)
    {
        if (!GameManager.Instance.IsCreatureCollected(creatureId))
            return;

        selectedCreature = creatureId;

        for (int i = 0; i < creatureSlots.Length; i++)
        {
            creatureSlots[i].image.color =
                i == selectedCreature ? selectedColor : discoveredColor;
        }

        if (creatureId == 0)
        {
            previewText.gameObject.SetActive(false);
            previewDragon.SetActive(true);
        }
        else
        {
            previewDragon.SetActive(false);
            previewText.gameObject.SetActive(true);
            previewText.text =
                creatureNames[creatureId] + "\n\n3D PREVIEW COMING SOON";
        }
    }

}

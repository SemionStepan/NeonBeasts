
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

    [Header("Preview Models")]
    [SerializeField] private TMP_Text previewText;
    [SerializeField] private GameObject previewDragon;
    [SerializeField] private GameObject previewWolf;
    [SerializeField] private GameObject previewFox;
    [SerializeField] private GameObject previewBear;
    [SerializeField] private GameObject previewDeer;

    private readonly string[] creatureNames =
    {
        "DRAGON",
        "WOLF",
        "FOX",
        "BEAR",
        "DEER"
    };

    private readonly Color discoveredColor =
        new Color32(18, 59, 80, 255);

    private readonly Color lockedColor =
        new Color32(20, 25, 38, 255);

    private readonly Color selectedColor =
        new Color32(0, 170, 210, 255);

    private int selectedCreature = -1;

    private GameObject[] previewModels;

    private void Awake()
    {
        previewModels = new GameObject[]
        {
            previewDragon,
            previewWolf,
            previewFox,
            previewBear,
            previewDeer
        };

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
        HideAllPreviews();
    }

    private void OpenCollection()
    {
        AudioManager.Instance?.PlayPanelOpen();

        collectionButton.gameObject.SetActive(false);
        collectionPanel.SetActive(true);

        RefreshCollection();
    }

    private void CloseCollection()
    {
        AudioManager.Instance?.PlayPanelClose();

        collectionPanel.SetActive(false);
        collectionButton.gameObject.SetActive(true);

        HideAllPreviews();
    }

    private void RefreshCollection()
    {
        selectedCreature = -1;
        HideAllPreviews();

        for (int i = 0; i < creatureSlots.Length; i++)
        {
            bool isCollected =
                GameManager.Instance.IsCreatureCollected(i);

            TMP_Text slotText =
                creatureSlots[i].GetComponentInChildren<TMP_Text>();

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

        previewText.text = "SELECT A BEAST";
        previewText.gameObject.SetActive(true);
    }

    private void SelectCreature(int creatureId)
    {
        if (!GameManager.Instance.IsCreatureCollected(creatureId))
            return;

        AudioManager.Instance?.PlaySelect();

        selectedCreature = creatureId;

        for (int i = 0; i < creatureSlots.Length; i++)
        {
            creatureSlots[i].image.color =
                i == selectedCreature ? selectedColor : discoveredColor;
        }

        HideAllPreviews();

        if (creatureId >= 0 && creatureId < previewModels.Length &&
            previewModels[creatureId] != null)
        {
            previewText.gameObject.SetActive(false);
            previewModels[creatureId].SetActive(true);
        }
        else
        {
            previewText.gameObject.SetActive(true);
            previewText.text = creatureNames[creatureId] +
                "\n\nPREVIEW NOT ASSIGNED";
        }
    }

    private void HideAllPreviews()
    {
        if (previewModels == null)
            return;

        foreach (GameObject model in previewModels)
        {
            if (model != null)
                model.SetActive(false);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AnimalSelectionManager : MonoBehaviour
{
    [Header("Animal Data")]
    [SerializeField] private AnimalData[] animals;

    [Header("UI References")]
    [SerializeField] private TMP_Text animalNameText;
    [SerializeField] private TMP_Text selectButtonText;
    [SerializeField] private Button selectButton;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;

    [Header("Button Sprites")]
    [SerializeField] private Sprite selectSprite;
    [SerializeField] private Sprite selectedSprite;

    [Header("Runtime Information")]
    [SerializeField] private int currentIndex;
    [SerializeField] private string selectedAnimalID;

    private const string SelectedKey = "SelectedAnimal";

    private void Awake()
    {
        previousButton.onClick.AddListener(PreviousAnimal);
        nextButton.onClick.AddListener(NextAnimal);
        selectButton.onClick.AddListener(SelectAnimal);
    }

    private void OnEnable()
    {
        if (animals == null || animals.Length == 0)
            return;

        selectedAnimalID = PlayerPrefs.GetString(
            SelectedKey,
            animals[0].animalID
        );

        currentIndex = System.Array.FindIndex(
            animals,
            animal => animal.animalID == selectedAnimalID
        );

        if (currentIndex < 0)
        {
            currentIndex = 0;
            selectedAnimalID = animals[0].animalID;
        }

        RefreshUI();
    }

    public void NextAnimal()
    {
        if (animals.Length == 0)
            return;

        currentIndex++;

        if (currentIndex >= animals.Length)
            currentIndex = 0;

        RefreshUI();
    }

    public void PreviousAnimal()
    {
        if (animals.Length == 0)
            return;

        currentIndex--;

        if (currentIndex < 0)
            currentIndex = animals.Length - 1;

        RefreshUI();
    }

    public void SelectAnimal()
    {
        if (animals.Length == 0)
            return;

        selectedAnimalID = animals[currentIndex].animalID;

        PlayerPrefs.SetString(
            SelectedKey,
            selectedAnimalID
        );

        PlayerPrefs.Save();

        RefreshUI();

        Debug.Log("Selected Animal: " + selectedAnimalID);
    }

    private void RefreshUI()
    {
        for (int i = 0; i < animals.Length; i++)
        {
            if (animals[i].previewModel != null)
            {
                animals[i].previewModel.SetActive(
                    i == currentIndex
                );
            }
        }

        AnimalData animal = animals[currentIndex];

        animalNameText.text = animal.animalName;

        bool isSelected =
            animal.animalID == selectedAnimalID;

        selectButtonText.text =
            isSelected ? "SELECTED" : "SELECT";

        selectButton.image.sprite =
            isSelected ? selectedSprite : selectSprite;

        selectButton.interactable = !isSelected;

        previousButton.interactable = animals.Length > 1;
        nextButton.interactable = animals.Length > 1;
    }

    private void OnDestroy()
    {
        previousButton.onClick.RemoveListener(PreviousAnimal);
        nextButton.onClick.RemoveListener(NextAnimal);
        selectButton.onClick.RemoveListener(SelectAnimal);
    }
}
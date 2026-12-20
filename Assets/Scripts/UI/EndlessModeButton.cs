using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class EndlessModeButton : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        // Endless luôn được mở khóa
        button.interactable = true;

        button.onClick.AddListener(OnEndlessClicked);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnEndlessClicked);
    }

    private void OnEndlessClicked()
    {
        if (SelectBoosterUI.Instance != null)
        {
            SelectBoosterUI.Instance.OpenPopup(0);
        }
        else
        {
            Debug.LogError("SelectBoosterUI not found!");
        }
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectiveUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private Image progressFill;

    [Header("Panel References")]
    [SerializeField] private GameObject objectivePanel;

    private ObjectiveManager objectiveManager;

    private void Start()
    {
        // Kiểm tra chế độ Endless
        bool isEndless =
            LevelManager.Instance != null &&
            LevelManager.Instance.IsEndlessMode;

        // Ẩn nhiệm vụ khi chơi Endless
        if (isEndless)
        {
            if (objectivePanel != null)
            {
                objectivePanel.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }

            return;
        }

        // Hiển thị nhiệm vụ ở Level thường
        if (objectivePanel != null)
        {
            objectivePanel.SetActive(true);
        }

        objectiveManager = ObjectiveManager.Instance;

        if (objectiveManager == null)
        {
            Debug.LogError("ObjectiveManager not found!");
            return;
        }

        objectiveManager.OnProgressChanged += UpdateUI;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (objectiveManager == null)
            return;

        LevelData data = objectiveManager.CurrentLevelData;

        if (data == null)
            return;

        objectiveText.text =
            data.objectiveDescription.ToUpper();

        float progress =
            (float)objectiveManager.CurrentProgress /
            Mathf.Max(1, data.targetAmount);

        progressFill.fillAmount =
            Mathf.Clamp01(progress);
    }

    private void OnDestroy()
    {
        if (objectiveManager != null)
        {
            objectiveManager.OnProgressChanged -= UpdateUI;
        }
    }
}
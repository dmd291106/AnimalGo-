
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectiveUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private Image progressFill;

    private ObjectiveManager objectiveManager;

    private void Start()
    {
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

        progressFill.fillAmount = Mathf.Clamp01(progress);
    }

    private void OnDestroy()
    {
        if (objectiveManager != null)
        {
            objectiveManager.OnProgressChanged -= UpdateUI;
        }
    }
}

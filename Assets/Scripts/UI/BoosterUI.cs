
using UnityEngine;
using UnityEngine.UI;

public class BoosterUI : MonoBehaviour
{
    public enum BoosterType
    {
        Shield,
        Magnet
    }

    [Header("Booster Type")]
    public BoosterType boosterType;

    [Header("Player References")]
    public PlayerShield playerShield;
    public PlayerMagnet playerMagnet;

    [Header("UI References")]
    public GameObject boosterPanel;
    public Image durationRing;

    [Header("Duration Colors")]
    public Color activeColor = new Color32(133, 213, 42, 255);
    public Color warningColor = new Color32(255, 202, 40, 255);
    public Color expiringColor = new Color32(239, 68, 68, 255);

    [Header("Duration Thresholds")]
    [Range(0f, 1f)]
    public float warningThreshold = 0.5f;

    [Range(0f, 1f)]
    public float expiringThreshold = 0.2f;

    private void Start()
    {
        UpdateBoosterUI();
    }

    private void LateUpdate()
    {
        UpdateBoosterUI();
    }

    private void UpdateBoosterUI()
    {
        bool isActive = false;
        float normalizedDuration = 0f;

        switch (boosterType)
        {
            case BoosterType.Shield:
                if (playerShield != null)
                {
                    isActive = playerShield.IsActive;
                    normalizedDuration =
                        playerShield.NormalizedDuration;
                }
                break;

            case BoosterType.Magnet:
                if (playerMagnet != null)
                {
                    isActive = playerMagnet.IsActive;
                    normalizedDuration =
                        playerMagnet.NormalizedDuration;
                }
                break;
        }

        // Ẩn hoặc hiện Booster
        if (boosterPanel != null &&
            boosterPanel.activeSelf != isActive)
        {
            boosterPanel.SetActive(isActive);
        }

        if (!isActive || durationRing == null)
            return;

        // Cập nhật vòng thời gian
        durationRing.fillAmount = normalizedDuration;

        // Thay đổi màu theo thời gian còn lại
        if (normalizedDuration <= expiringThreshold)
        {
            durationRing.color = expiringColor;
        }
        else if (normalizedDuration <= warningThreshold)
        {
            durationRing.color = warningColor;
        }
        else
        {
            durationRing.color = activeColor;
        }
    }
}

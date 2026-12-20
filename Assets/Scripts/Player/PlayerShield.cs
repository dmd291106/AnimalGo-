using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [Header("Shield Settings")]
    public float shieldDuration = 10f;

    [Header("References")]
    public GameObject shieldEffect;

    [Header("Shield Break VFX")]
    [SerializeField] private GameObject shieldBreakVFX;
    [SerializeField] private float breakHeightOffset = 0f;

    public bool IsActive { get; private set; }
    public float RemainingTime { get; private set; }

    public float NormalizedDuration =>
        shieldDuration > 0
        ? Mathf.Clamp01(RemainingTime / shieldDuration)
        : 0f;

    private void Awake()
    {
        shieldDuration = PlayerData.ShieldDuration;
    }

    private void Start()
    {
        DeactivateShield();
    }

    private void Update()
    {
        if (!IsActive) return;

        RemainingTime -= Time.deltaTime;

        if (RemainingTime <= 0f)
        {
            DeactivateShield();
        }
    }

    public void ActivateShield()
    {
        IsActive = true;
        RemainingTime = shieldDuration;

        if (shieldEffect != null)
        {
            shieldEffect.SetActive(true);
        }

        // Phát SFX kích hoạt Booster
        SFXManager.Instance?.PlayBoosterActivate();

        Debug.Log("[SHIELD] Đã kích hoạt!");
    }

    public void DeactivateShield()
    {
        IsActive = false;
        RemainingTime = 0f;

        if (shieldEffect != null)
        {
            shieldEffect.SetActive(false);
        }
    }

    public bool AbsorbHit()
    {
        Debug.Log("[SHIELD] Kiểm tra: " + IsActive);

        if (!IsActive) return false;

        // Phát hiệu ứng vỡ khiên
        PlayShieldBreakVFX();

        // Phát âm thanh vỡ khiên
        SFXManager.Instance?.PlayShieldBreak();

        // Tắt khiên sau khi chặn va chạm
        DeactivateShield();

        Debug.Log("[SHIELD] Đã chặn va chạm!");

        return true;
    }

    private void PlayShieldBreakVFX()
    {
        if (shieldBreakVFX == null)
            return;

        Vector3 spawnPosition;

        if (shieldEffect != null)
        {
            spawnPosition = shieldEffect.transform.position;
        }
        else
        {
            spawnPosition = transform.position
                            + Vector3.up * 0.35f;
        }

        spawnPosition += Vector3.up * breakHeightOffset;

        Instantiate(
            shieldBreakVFX,
            spawnPosition,
            Quaternion.identity
        );
    }
}
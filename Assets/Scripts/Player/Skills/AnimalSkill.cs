using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class AnimalSkill : MonoBehaviour
{
    [Header("Skill Data")]
    [SerializeField]
    private AnimalSkillData skillData;

    [Header("Animation")]
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private string skillAnimationParameter =
        "IsSkillActive";

    private PlayerController player;

    public AnimalSkillData Data => skillData;

    public int Charge { get; private set; }
    public float Remaining { get; private set; }

    public bool IsActive => Remaining > 0f;

    public int RequiredCoins =>
        skillData != null
        ? Mathf.Max(1, skillData.requiredCoins)
        : 100;

    public float ChargeRatio =>
        (float)Charge / RequiredCoins;

    public float DurationRatio =>
        skillData != null
        ? Mathf.Clamp01(
            Remaining /
            Mathf.Max(0.1f, skillData.duration)
        )
        : 0f;

    public bool IsReady =>
        Charge >= RequiredCoins;

    public bool CanActivate =>
        skillData != null &&
        player != null &&
        player.CanStartSkill &&
        !IsActive &&
        IsReady;

    // =========================
    // MOVEMENT EFFECTS
    // =========================

    public float SpeedMultiplier =>
        IsActive && skillData != null
        ? skillData.speedMultiplier
        : 1f;

    public float JumpMultiplier =>
        IsActive && skillData != null
        ? skillData.jumpMultiplier
        : 1f;

    // =========================
    // PROTECTION EFFECTS
    // =========================

    public bool IsInvincible =>
        IsActive &&
        skillData != null &&
        skillData.isInvincible;

    // =========================
    // CONTROL SETTINGS
    // =========================

    public bool CanJump =>
        !IsActive ||
        skillData == null ||
        skillData.allowJump;

    public bool CanSlide =>
        !IsActive ||
        skillData == null ||
        skillData.allowSlide;

    public bool CanChangeLane =>
        !IsActive ||
        skillData == null ||
        skillData.allowLaneChange;

    // =========================
    // INITIALIZATION
    // =========================

    private void Awake()
    {
        player = GetComponent<PlayerController>();

        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>();
        }
    }

    // =========================
    // UPDATE SKILL
    // =========================

    private void Update()
    {
        if (player == null)
            return;

        if (player.isGameOver ||
            player.isLevelCompleted)
        {
            if (IsActive)
                StopSkill();

            return;
        }

        if (!IsActive)
            return;

        Remaining = Mathf.Max(
            0f,
            Remaining - Time.deltaTime
        );

        // Hết thời gian Skill
        if (Remaining <= 0f)
        {
            StopSkill();
        }
    }

    // =========================
    // CHARGE SKILL
    // =========================

    public void AddCharge(int amount)
    {
        if (skillData == null || amount <= 0)
            return;

        if (IsActive &&
            !skillData.allowChargeWhileActive)
            return;

        Charge = Mathf.Min(
            RequiredCoins,
            Charge + amount
        );
    }

    // =========================
    // ACTIVATE SKILL
    // =========================

    public void Activate()
    {
        if (!CanActivate)
            return;

        Charge = 0;
        Remaining = skillData.duration;

        // Bật Animation Skill
        SetSkillAnimation(true);

        // Phát âm thanh kích hoạt,
        // sau đó tự chuyển sang SkillDuration
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySkillSFX();
        }

        Debug.Log(
            "[AnimalSkill] Activated: " +
            skillData.skillName
        );
    }

    // =========================
    // STOP SKILL
    // =========================

    public void StopSkill()
    {
        Remaining = 0f;

        // Tắt Animation Skill
        SetSkillAnimation(false);

        // Dừng toàn bộ âm thanh Skill
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.StopSkillSFX();
        }
    }

    // =========================
    // ANIMATION
    // =========================

    private void SetSkillAnimation(bool active)
    {
        if (animator == null ||
            string.IsNullOrEmpty(
                skillAnimationParameter
            ))
            return;

        animator.SetBool(
            skillAnimationParameter,
            active
        );
    }

    // =========================
    // RESET SKILL
    // =========================

    public void ResetSkill()
    {
        Charge = 0;

        StopSkill();
    }

    // =========================
    // CHANGE SKILL DATA
    // =========================

    public void SetSkillData(
        AnimalSkillData newData
    )
    {
        ResetSkill();

        skillData = newData;
    }

    private void OnDisable()
    {
        StopSkill();
    }
}
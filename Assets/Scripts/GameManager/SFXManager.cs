using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [Header("Gameplay SFX")]
    public EventReference jumpEvent;
    public EventReference slideEvent;
    public EventReference stumbleEvent;
    public EventReference deathEvent;
    public EventReference powerUpEvent;

    [Header("Booster SFX")]
    public EventReference boosterPickupEvent;
    public EventReference boosterActivateEvent;
    public EventReference shieldBreakEvent;

    [Header("Skill SFX")]
    public EventReference skillActivateEvent;
    public EventReference skillDurationEvent;
    public EventReference obstacleBreakEvent;

    private EventInstance skillActivateInstance;
    private EventInstance skillDurationInstance;

    private bool isSkillSFXActive;
    private bool isWaitingForActivate;

    [Header("Result SFX")]
    public EventReference levelCompletedEvent;
    public EventReference gameOverEvent;
    public EventReference rewardEvent;

    [Header("Coin Combo")]
    public EventReference coinEvent;

    [SerializeField] private float comboResetDelay = 0.65f;
    [SerializeField] private int maxComboSteps = 10;

    private int coinComboCount = 0;
    private float lastCoinTime = -10f;

    [Header("Run Footstep")]
    public EventReference runEvent;

    [SerializeField] private float slowStepInterval = 0.24f;
    [SerializeField] private float fastStepInterval = 0.13f;

    private float stepTimer = 0f;

    [Header("UI SFX")]
    public EventReference uiClickEvent;
    public EventReference uiCloseEvent;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        UpdateSkillSFX();
    }

    // ===== ONE SHOT =====

    public void PlayOneShot(EventReference sfxEvent)
    {
        if (!sfxEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(sfxEvent);
        }
    }

    // ===== BOOSTER SFX =====

    public void PlayBoosterPickup()
    {
        PlayOneShot(boosterPickupEvent);
    }

    public void PlayBoosterActivate()
    {
        PlayOneShot(boosterActivateEvent);
    }

    public void PlayShieldBreak()
    {
        PlayOneShot(shieldBreakEvent);
    }

    // ===== RESULT SFX =====

    public void PlayLevelCompleted()
    {
        PlayOneShot(levelCompletedEvent);
    }

    public void PlayGameOver()
    {
        PlayOneShot(gameOverEvent);
    }

    public void PlayReward()
    {
        PlayOneShot(rewardEvent);
    }

    // ===== SKILL SFX =====

    public void PlaySkillSFX()
    {
        // Dọn âm thanh kỹ năng cũ nếu còn
        StopSkillSFX();

        isSkillSFXActive = true;

        // Phát âm thanh kích hoạt trước
        if (!skillActivateEvent.IsNull)
        {
            skillActivateInstance =
                RuntimeManager.CreateInstance(
                    skillActivateEvent
                );

            if (skillActivateInstance.isValid())
            {
                FMOD.RESULT result =
                    skillActivateInstance.start();

                if (result == FMOD.RESULT.OK)
                {
                    isWaitingForActivate = true;
                    return;
                }

                ReleaseSkillInstance(
                    ref skillActivateInstance
                );
            }
        }

        // Nếu không có Activate thì phát Duration luôn
        StartSkillDuration();
    }

    private void UpdateSkillSFX()
    {
        if (!isSkillSFXActive) return;

        bool isPaused = Time.timeScale <= 0f;

        // Đồng bộ âm thanh với Pause
        if (skillActivateInstance.isValid())
        {
            skillActivateInstance.setPaused(isPaused);
        }

        if (skillDurationInstance.isValid())
        {
            skillDurationInstance.setPaused(isPaused);
        }

        if (isPaused) return;

        // Chờ Activate phát xong
        if (isWaitingForActivate)
        {
            if (!skillActivateInstance.isValid())
            {
                isWaitingForActivate = false;
                StartSkillDuration();
                return;
            }

            FMOD.RESULT result =
                skillActivateInstance.getPlaybackState(
                    out PLAYBACK_STATE state
                );

            if (result != FMOD.RESULT.OK ||
                state == PLAYBACK_STATE.STOPPED)
            {
                ReleaseSkillInstance(
                    ref skillActivateInstance
                );

                isWaitingForActivate = false;

                // Activate đã kết thúc
                StartSkillDuration();
            }
        }
    }

    private void StartSkillDuration()
    {
        if (!isSkillSFXActive) return;
        if (skillDurationEvent.IsNull) return;
        if (skillDurationInstance.isValid()) return;

        skillDurationInstance =
            RuntimeManager.CreateInstance(
                skillDurationEvent
            );

        if (skillDurationInstance.isValid())
        {
            skillDurationInstance.start();

            skillDurationInstance.setPaused(
                Time.timeScale <= 0f
            );
        }
    }

    public void StopSkillSFX()
    {
        isSkillSFXActive = false;
        isWaitingForActivate = false;

        ReleaseSkillInstance(
            ref skillActivateInstance
        );

        ReleaseSkillInstance(
            ref skillDurationInstance
        );
    }

    private void ReleaseSkillInstance(
        ref EventInstance instance)
    {
        if (instance.isValid())
        {
            instance.stop(
                FMOD.Studio.STOP_MODE.IMMEDIATE
            );

            instance.release();
        }

        instance = default;
    }

    public void PlayObstacleBreak()
    {
        PlayOneShot(obstacleBreakEvent);
    }

    // ===== COIN COMBO =====

    public void PlayCoinSFX()
    {
        if (coinEvent.IsNull) return;

        if (Time.time - lastCoinTime <= comboResetDelay)
        {
            coinComboCount = Mathf.Min(
                coinComboCount + 1,
                maxComboSteps
            );
        }
        else
        {
            coinComboCount = 0;
        }

        lastCoinTime = Time.time;

        float comboRatio =
            (float)coinComboCount /
            Mathf.Max(1, maxComboSteps);

        EventInstance coinInstance =
            RuntimeManager.CreateInstance(coinEvent);

        coinInstance.setParameterByName(
            "CoinCombo",
            comboRatio
        );

        coinInstance.start();
        coinInstance.release();
    }

    // ===== RUN FOOTSTEP =====

    public void UpdateFootsteps(
        bool isGroundedAndRunning,
        float speedRatio)
    {
        // Không phát bước chân khi đang Roll
        if (isSkillSFXActive ||
            !isGroundedAndRunning ||
            runEvent.IsNull)
        {
            stepTimer = 0f;
            return;
        }

        float currentInterval = Mathf.Lerp(
            slowStepInterval,
            fastStepInterval,
            speedRatio
        );

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            EventInstance stepInstance =
                RuntimeManager.CreateInstance(runEvent);

            stepInstance.setParameterByName(
                "Speed",
                speedRatio
            );

            stepInstance.start();
            stepInstance.release();

            stepTimer = currentInterval;
        }
    }

    // ===== UI SFX =====

    public void PlayUIClick()
    {
        PlayOneShot(uiClickEvent);
    }

    public void PlayUIClose()
    {
        PlayOneShot(uiCloseEvent);
    }

    private void OnDisable()
    {
        StopSkillSFX();
    }

    private void OnDestroy()
    {
        StopSkillSFX();

        if (Instance == this)
        {
            Instance = null;
        }
    }
}
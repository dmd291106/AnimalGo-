using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Animator anim;
    private PlayerShield playerShield;
    private AnimalSkill animalSkill;

    [Header("Obstacle Break VFX")]
    [SerializeField] private GameObject obstacleBreakVFX;
    [SerializeField] private float obstacleBreakHeightOffset = 0.5f;
    [SerializeField] private bool debugBreakVFX = true;

    [Header("UI References")]
    public GameOverUI gameOverUI;

    [Header("Movement Settings")]
    public float forwardSpeed = 5f;
    public float maxSpeed = 18f;
    public float speedIncreaseRate = 0.25f;
    private float startSpeed;

    [Header("Lane Settings")]
    public float laneDistance = 1.5f;
    public float laneChangeSpeed = 7f;
    private int currentLane = 1;
    private int previousLane = 1;

    [Header("Stumble Settings")]
    private float lastStumbleTime = -10f;
    private float stumbleCooldown = 0.7f;

    [Header("Jump Settings")]
    public float jumpHeight = 1.7f;
    public float gravity = 20f;
    public float verticalVelocity = 0f;
    public float fastfallForce = 5f;

    [Header("Slide Settings")]
    public float slideDuration = 0.8f;
    public float slideHeight = 0.35f;
    public float slideRadius = 0.175f;
    public float fastFallMultiplier = 1.0f;

    public float originalHeight;
    public float originalRadius;
    public Vector3 originalCenter;

    private bool isSliding = false;
    private Coroutine slideCorutine;

    [Header("Game State")]
    public bool isGameStarted = true;
    public bool isGameOver = false;
    public bool isLevelCompleted = false;
    public bool IsEndlessMode =>
    LevelManager.Instance != null &&
    LevelManager.Instance.IsEndlessMode;

    // =========================
    // ANIMAL SKILL
    // =========================

    public bool IsSkillActive =>
        animalSkill != null &&
        animalSkill.IsActive;

    public bool IsInvincible =>
        animalSkill != null &&
        animalSkill.IsInvincible;

    public bool CanStartSkill =>
        isGameStarted &&
        !isGameOver &&
        !isLevelCompleted &&
        Time.timeScale > 0f &&
        controller != null &&
        controller.isGrounded &&
        !isSliding;

    public float EffectiveSpeed =>
        forwardSpeed *
        (animalSkill != null
            ? animalSkill.SpeedMultiplier
            : 1f);

    public void AddSkillCharge(int amount)
    {
        if (animalSkill != null)
        {
            animalSkill.AddCharge(amount);
        }
    }

    // =========================
    // INITIALIZATION
    // =========================

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
        playerShield = GetComponent<PlayerShield>();
        animalSkill = GetComponent<AnimalSkill>();

        startSpeed = forwardSpeed;

        originalHeight = controller.height;
        originalRadius = controller.radius;
        originalCenter = controller.center;
    }

    private void Start()
    {
        if (anim != null)
        {
            anim.SetBool("IsRunning", isGameStarted);
        }

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.InitSpeedRange(
                startSpeed,
                maxSpeed
            );
        }
    }

    // =========================
    // UPDATE
    // =========================

    private void Update()
    {
        if (isGameOver ||
            isLevelCompleted ||
            Time.timeScale == 0f)
            return;

        // Bat dau chay bang PC hoac Mobile
        if (!isGameStarted)
        {
            bool keyboardStart =
                Keyboard.current != null &&
                Keyboard.current.anyKey.wasPressedThisFrame;

            bool mobileStart =
                MobileInput.Instance != null &&
                MobileInput.Instance.HasSwipe;

            if (!keyboardStart && !mobileStart)
                return;

            isGameStarted = true;

            if (anim != null)
            {
                anim.SetBool("IsRunning", true);
            }
        }

        UpdateSpeed();

        // Kiem tra Skill co cho phep chuyen lan
        if (animalSkill == null ||
            animalSkill.CanChangeLane)
        {
            LaneSwitching();
        }

        JumpAndSlide();
        ApplyMovement();

        if (isGameOver || isLevelCompleted)
            return;

        // Footstep SFX
        if (SFXManager.Instance != null)
        {
            bool isRunningOnGround =
                controller.isGrounded &&
                !isSliding &&
                !isGameOver &&
                !isLevelCompleted;

            float speedRatio = Mathf.InverseLerp(
                startSpeed,
                maxSpeed,
                EffectiveSpeed
            );

            SFXManager.Instance.UpdateFootsteps(
                isRunningOnGround,
                speedRatio
            );
        }
    }

    // =========================
    // SPEED
    // =========================

    private void UpdateSpeed()
    {
        if (forwardSpeed < maxSpeed)
        {
            forwardSpeed +=
                speedIncreaseRate * Time.deltaTime;

            forwardSpeed = Mathf.Min(
                forwardSpeed,
                maxSpeed
            );
        }

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.SetMusicSpeed(
                EffectiveSpeed
            );
        }
    }

    // =========================
    // JUMP AND SLIDE
    // =========================

    private void JumpAndSlide()
    {
        // PC: W hoac Space
        // Mobile: Vuot len

        bool isJumpPressed =
            (
                Keyboard.current != null &&
                (
                    Keyboard.current.wKey.wasPressedThisFrame ||
                    Keyboard.current.spaceKey.wasPressedThisFrame
                )
            )
            ||
            (
                MobileInput.Instance != null &&
                MobileInput.Instance.SwipeUp
            );

        // PC: S
        // Mobile: Vuot xuong

        bool isDownPressed =
            (
                Keyboard.current != null &&
                Keyboard.current.sKey.wasPressedThisFrame
            )
            ||
            (
                MobileInput.Instance != null &&
                MobileInput.Instance.SwipeDown
            );

        // Kiem tra quyen dieu khien cua Skill
        if (animalSkill != null)
        {
            if (!animalSkill.CanJump)
            {
                isJumpPressed = false;
            }

            if (!animalSkill.CanSlide)
            {
                isDownPressed = false;
            }
        }

        if (controller.isGrounded)
        {
            verticalVelocity = -2f;

            if (isJumpPressed)
            {
                if (isSliding)
                    EndSlide();

                float jumpMultiplier =
                    animalSkill != null
                    ? animalSkill.JumpMultiplier
                    : 1f;

                verticalVelocity = Mathf.Sqrt(
                    2f * gravity *
                    jumpHeight * jumpMultiplier
                );

                // Giu animation Roll khi nhay
                if (anim != null && !IsSkillActive)
                {
                    anim.SetTrigger("Jump");
                }

                if (SFXManager.Instance != null)
                {
                    SFXManager.Instance.PlayOneShot(
                        SFXManager.Instance.jumpEvent
                    );
                }
            }
            else if (
                isDownPressed &&
                !isSliding &&
                Time.time - lastStumbleTime >= stumbleCooldown
            )
            {
                StartSlide();
            }
        }
        else
        {
            // Fast Fall
            if (isDownPressed)
            {
                verticalVelocity =
                    -fastfallForce * fastFallMultiplier;

                if (!isSliding)
                    StartSlide();
            }
            else
            {
                verticalVelocity -=
                    gravity * Time.deltaTime;
            }
        }
    }

    // =========================
    // SLIDE
    // =========================

    private void StartSlide()
    {
        if (slideCorutine != null)
        {
            StopCoroutine(slideCorutine);
        }

        slideCorutine = StartCoroutine(
            SlideRoutine()
        );
    }

    private IEnumerator SlideRoutine()
    {
        isSliding = true;

        if (anim != null)
        {
            anim.ResetTrigger("Slide");
            anim.SetTrigger("Slide");
        }

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayOneShot(
                SFXManager.Instance.slideEvent
            );
        }

        controller.radius = slideRadius;
        controller.height = slideHeight;

        controller.center = new Vector3(
            originalCenter.x,
            (slideHeight / 2f) + controller.skinWidth,
            originalCenter.z
        );

        yield return new WaitForSeconds(slideDuration);

        EndSlide();
    }

    private void EndSlide()
    {
        if (!isSliding)
            return;

        if (slideCorutine != null)
        {
            StopCoroutine(slideCorutine);
            slideCorutine = null;
        }

        isSliding = false;

        if (anim != null)
        {
            anim.ResetTrigger("Slide");
        }

        controller.height = originalHeight;
        controller.radius = originalRadius;
        controller.center = originalCenter;
    }

    // =========================
    // LANE SWITCHING
    // =========================

    private void LaneSwitching()
    {
        // PC: A
        // Mobile: Vuot trai

        bool moveLeft =
            (
                Keyboard.current != null &&
                Keyboard.current.aKey.wasPressedThisFrame
            )
            ||
            (
                MobileInput.Instance != null &&
                MobileInput.Instance.SwipeLeft
            );

        // PC: D
        // Mobile: Vuot phai

        bool moveRight =
            (
                Keyboard.current != null &&
                Keyboard.current.dKey.wasPressedThisFrame
            )
            ||
            (
                MobileInput.Instance != null &&
                MobileInput.Instance.SwipeRight
            );

        if (moveLeft && currentLane > 0)
        {
            previousLane = currentLane;
            currentLane--;
        }
        else if (moveRight && currentLane < 2)
        {
            previousLane = currentLane;
            currentLane++;
        }
    }

    // =========================
    // MOVEMENT
    // =========================

    private void ApplyMovement()
    {
        if (Time.deltaTime <= 0f)
            return;

        float targetX =
            (currentLane - 1) * laneDistance;

        float newX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            laneChangeSpeed * Time.deltaTime
        );

        float deltaX =
            newX - transform.position.x;

        Vector3 move = new Vector3(
            deltaX / Time.deltaTime,
            verticalVelocity,
            EffectiveSpeed
        );

        controller.Move(move * Time.deltaTime);
    }

    // =========================
    // COLLISION
    // =========================

    private void OnControllerColliderHit(
        ControllerColliderHit hit
    )
    {
        if (isGameOver || isLevelCompleted)
            return;

        if (!hit.gameObject.CompareTag("Obstacle"))
            return;

        // Pha huy chuong ngai vat khi su dung Skill
        if (IsInvincible)
        {
            if (!hit.gameObject.activeInHierarchy)
                return;

            if (debugBreakVFX)
            {
                Debug.Log(
                    "[Roll] Hit: " + hit.gameObject.name
                );
            }

            // Tao hieu ung pha huy
            SpawnObstacleBreakVFX(hit.point);

            // An chuong ngai vat
            hit.gameObject.SetActive(false);

            return;
        }

        if (Time.time - lastStumbleTime < stumbleCooldown)
            return;

        // Va cham ngang hong
        if (Mathf.Abs(hit.normal.x) >
            Mathf.Abs(hit.normal.z))
        {
            if (isSliding)
                EndSlide();

            lastStumbleTime = Time.time;
            currentLane = previousLane;

            if (anim != null)
            {
                anim.ResetTrigger("Stumble");
                anim.SetTrigger("Stumble");
            }

            if (SFXManager.Instance != null)
            {
                SFXManager.Instance.PlayOneShot(
                    SFXManager.Instance.stumbleEvent
                );
            }
        }

        // Va cham truc dien
        else if (hit.normal.z < -0.5f)
        {
            // Kiem tra Shield
            if (playerShield != null &&
                playerShield.AbsorbHit())
            {
                // Phat VFX pha huy chuong ngai vat
                SpawnObstacleBreakVFX(hit.point);

                // An chuong ngai vat giong Roll
                hit.gameObject.SetActive(false);

                Debug.Log("[Shield] Obstacle destroyed!");

                return;
            }

            GameOver();
        }
    }

    // =========================
    // OBSTACLE BREAK VFX
    // =========================

    private void SpawnObstacleBreakVFX(
    Vector3 hitPosition
)
    {
        // Phát âm thanh phá hủy vật cản
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayObstacleBreak();
        }

        if (obstacleBreakVFX == null)
        {
            if (debugBreakVFX)
            {
                Debug.LogWarning(
                    "[Roll] Missing Break VFX Prefab!"
                );
            }

            return;
        }

        // Nâng VFX lên để tránh bị mặt đất che
        Vector3 spawnPosition =
            hitPosition +
            Vector3.up * obstacleBreakHeightOffset;

        // Tạo VFX độc lập với chướng ngại vật
        GameObject vfx = Instantiate(
            obstacleBreakVFX,
            spawnPosition,
            Quaternion.identity
        );

        if (!vfx.activeSelf)
        {
            vfx.SetActive(true);
        }

        if (debugBreakVFX)
        {
            Debug.Log(
                "[Roll] Break VFX spawned at: " +
                spawnPosition
            );
        }
    }

    // =========================
    // GAME OVER
    // =========================

    private void GameOver()
    {
        if (isGameOver || isLevelCompleted)
            return;

        isGameOver = true;

        // Dung Skill
        if (animalSkill != null)
        {
            animalSkill.StopSkill();
        }

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.StopTracking();
        }

        if (isSliding)
            EndSlide();

        forwardSpeed = 0f;
        verticalVelocity = 0f;

        if (anim != null)
        {
            anim.SetBool("IsRunning", false);
            anim.SetTrigger("Die");
        }

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.StopMusic();
        }

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.UpdateFootsteps(
                false,
                0f
            );

            SFXManager.Instance.PlayOneShot(
                SFXManager.Instance.deathEvent
            );
        }

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }

        Debug.Log("[Player] Game Over!");
    }

    // =========================
    // LEVEL COMPLETED
    // =========================

    public void CompleteLevel()
    {
        if (IsEndlessMode)
            return;

        if (isGameOver || isLevelCompleted)
            return;

        isLevelCompleted = true;

        // Dung Skill
        if (animalSkill != null)
        {
            animalSkill.StopSkill();
        }

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.StopTracking();
        }

        if (isSliding)
            EndSlide();

        forwardSpeed = 0f;
        verticalVelocity = 0f;

        if (anim != null)
        {
            anim.SetBool("IsRunning", false);
        }

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.StopMusic();
        }

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.UpdateFootsteps(
                false,
                0f
            );
        }

        Debug.Log("[Player] Level Completed!");
    }
}
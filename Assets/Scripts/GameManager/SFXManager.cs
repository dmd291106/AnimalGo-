using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    // Gameplay SFX
    public EventReference jumpEvent;
    public EventReference slideEvent;
    public EventReference stumbleEvent;
    public EventReference deathEvent;
    public EventReference powerUpEvent;

    // Coin Combo 
    public EventReference coinEvent;
    [SerializeField] private float comboResetDelay = 0.65f; // Quá 0.65s không ăn xu sẽ reset cao độ về gốc
    [SerializeField] private int maxComboSteps = 10;        // Ăn tới xu thứ 10 sẽ đạt cao độ tối đa
    private int coinComboCount = 0;
    private float lastCoinTime = -10f;

    // Run Footstep
    public EventReference runEvent;
    [SerializeField] private float slowStepInterval = 0.24f; // Khoảng cách giữa 2 bước khi chạy chậm
    [SerializeField] private float fastStepInterval = 0.13f; // Khoảng cách giữa 2 bước khi chạy tối đa
    private float stepTimer = 0f;

    // UI button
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

    // Phát các hiệu ứng ngắn đơn lẻ (Jump, Slide, Stumble, Death, PowerUp, UI...)
    public void PlayOneShot(EventReference sfxEvent)
    {
        if (!sfxEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(sfxEvent);
        }
    }

    // Phát tiếng ăn xu tăng dần cao độ theo chuỗi combo
    public void PlayCoinSFX()
    {
        if (coinEvent.IsNull) return;

        if (Time.time - lastCoinTime <= comboResetDelay)
        {
            coinComboCount = Mathf.Min(coinComboCount + 1, maxComboSteps);
        }
        else
        {
            coinComboCount = 0;
        }
        lastCoinTime = Time.time;

        float comboRatio = (float)coinComboCount / maxComboSteps;

        EventInstance coinInstance = RuntimeManager.CreateInstance(coinEvent);
        coinInstance.setParameterByName("CoinCombo", comboRatio);
        coinInstance.start();
        coinInstance.release(); // Giải phóng bộ nhớ ngay sau khi phát xong
    }

    // Cập nhật tiếng bước chân trái/phải luân phiên theo tốc độ chạy
    public void UpdateFootsteps(bool isGroundedAndRunning, float speedRatio)
    {
        if (!isGroundedAndRunning || runEvent.IsNull)
        {
            stepTimer = 0f;
            return;
        }

        float currentInterval = Mathf.Lerp(slowStepInterval, fastStepInterval, speedRatio);
        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            EventInstance stepInstance = RuntimeManager.CreateInstance(runEvent);
            stepInstance.setParameterByName("Speed", speedRatio);
            stepInstance.start();
            stepInstance.release();

            stepTimer = currentInterval;
        }
    }

    // Các hàm gọi nhanh cho UI Button (gắn trực tiếp vào sự kiện OnClick trong Unity Inspector)
    public void PlayUIClick() => PlayOneShot(uiClickEvent);
    public void PlayUIClose() => PlayOneShot(uiCloseEvent);
}
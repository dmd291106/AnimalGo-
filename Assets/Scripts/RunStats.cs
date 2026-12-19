using UnityEngine;

public class RunStats : MonoBehaviour
{
    public static RunStats Instance { get; private set; }

    [Header("References")]
    public PlayerController player;

    [Header("Score Settings")]
    public float scorePerMeter = 10f;

    public int Score { get; private set; }
    public int Coins { get; private set; }

    private float distance;
    private float lastZ;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Score = 0;
        Coins = 0;
        distance = 0f;

        if (player != null)
        {
            lastZ = player.transform.position.z;
        }
    }

    // =========================
    // UPDATE SCORE
    // =========================

    private void Update()
    {
        if (player == null)
            return;

        float currentZ = player.transform.position.z;

        if (player.isGameStarted &&
            !player.isGameOver &&
            !player.isLevelCompleted &&
            Time.timeScale > 0f)
        {
            float deltaZ = Mathf.Max(
                0f,
                currentZ - lastZ
            );

            distance += deltaZ;

            Score = Mathf.FloorToInt(
                distance * scorePerMeter
            );
        }

        lastZ = currentZ;
    }

    // =========================
    // COLLECT COINS
    // =========================

    public void AddCoin(int amount = 1)
    {
        // Không cộng Coin khi chưa bắt đầu,
        // đã thua, đã thắng hoặc đang Pause
        if (player == null ||
            !player.isGameStarted ||
            player.isGameOver ||
            player.isLevelCompleted ||
            Time.timeScale == 0f ||
            amount <= 0)
            return;

        Coins += amount;

        // Nạp năng lượng kỹ năng nhân vật
        player.AddSkillCharge(amount);

        // Cập nhật tiến độ Objective
        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.AddProgress(
                ObjectiveType.CollectCoins,
                amount
            );
        }

        Debug.Log("[RunStats] Coins: " + Coins);
    }

    // =========================
    // CLEANUP
    // =========================

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
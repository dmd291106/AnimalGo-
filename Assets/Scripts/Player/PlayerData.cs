using UnityEngine;
using System;

public static class PlayerData
{
    // =========================
    // PLAYER PREFS KEYS
    // =========================

    private const string TotalCoinsKey = "TotalCoins";
    private const string BestScoreKey = "BestScore";
    private const string EndlessBestScoreKey = "EndlessBestScore";
    private const string TotalDiamondsKey = "TotalDiamonds";

    private const string ShieldCountKey = "ShieldCount";
    private const string MagnetCountKey = "MagnetCount";

    private const string ShieldLevelKey = "ShieldLevel";
    private const string MagnetLevelKey = "MagnetLevel";

    // =========================
    // BOOSTER SETTINGS
    // =========================

    public const int MaxBoosterLevel = 5;

    private const float BaseDuration = 10f;
    private const float DurationPerLevel = 1f;

    private const float BaseMagnetArea = 5f;
    private const float AreaPerLevel = 0.5f;

    private static readonly int[] upgradePrices =
    {
        10000,
        20000,
        40000,
        80000
    };

    // Event cập nhật UI
    public static event Action OnDataChanged;

    // =========================
    // GET PLAYER DATA
    // =========================

    public static int TotalCoins =>
        PlayerPrefs.GetInt(TotalCoinsKey, 0);

    public static int TotalDiamonds =>
        PlayerPrefs.GetInt(TotalDiamondsKey, 0);

    // Best Score của Level thường
    public static int BestScore =>
        PlayerPrefs.GetInt(BestScoreKey, 0);

    // Best Score riêng của Endless
    public static int EndlessBestScore =>
        PlayerPrefs.GetInt(EndlessBestScoreKey, 0);

    public static int ShieldCount =>
        PlayerPrefs.GetInt(ShieldCountKey, 0);

    public static int MagnetCount =>
        PlayerPrefs.GetInt(MagnetCountKey, 0);

    // =========================
    // COINS
    // =========================

    public static void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        PlayerPrefs.SetInt(
            TotalCoinsKey,
            TotalCoins + amount
        );

        SaveData();
    }

    public static bool SpendCoins(int amount)
    {
        if (amount <= 0 || TotalCoins < amount)
            return false;

        PlayerPrefs.SetInt(
            TotalCoinsKey,
            TotalCoins - amount
        );

        SaveData();

        return true;
    }

    // =========================
    // DIAMONDS
    // =========================

    public static void AddDiamonds(int amount)
    {
        if (amount <= 0)
            return;

        PlayerPrefs.SetInt(
            TotalDiamondsKey,
            TotalDiamonds + amount
        );

        SaveData();
    }

    public static bool SpendDiamonds(int amount)
    {
        if (amount <= 0 || TotalDiamonds < amount)
            return false;

        PlayerPrefs.SetInt(
            TotalDiamondsKey,
            TotalDiamonds - amount
        );

        SaveData();

        return true;
    }

    // =========================
    // SHIELD INVENTORY
    // =========================

    public static void AddShield(int amount = 1)
    {
        if (amount <= 0)
            return;

        PlayerPrefs.SetInt(
            ShieldCountKey,
            ShieldCount + amount
        );

        SaveData();
    }

    public static bool UseShield(int amount = 1)
    {
        if (amount <= 0 || ShieldCount < amount)
            return false;

        PlayerPrefs.SetInt(
            ShieldCountKey,
            ShieldCount - amount
        );

        SaveData();

        return true;
    }

    // =========================
    // MAGNET INVENTORY
    // =========================

    public static void AddMagnet(int amount = 1)
    {
        if (amount <= 0)
            return;

        PlayerPrefs.SetInt(
            MagnetCountKey,
            MagnetCount + amount
        );

        SaveData();
    }

    public static bool UseMagnet(int amount = 1)
    {
        if (amount <= 0 || MagnetCount < amount)
            return false;

        PlayerPrefs.SetInt(
            MagnetCountKey,
            MagnetCount - amount
        );

        SaveData();

        return true;
    }

    // =========================
    // BOOSTER LEVEL
    // =========================

    public static int ShieldLevel
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetInt(ShieldLevelKey, 1),
                1,
                MaxBoosterLevel
            );
        }
    }

    public static int MagnetLevel
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetInt(MagnetLevelKey, 1),
                1,
                MaxBoosterLevel
            );
        }
    }

    // =========================
    // BOOSTER DURATION
    // =========================

    public static float GetBoosterDuration(int level)
    {
        level = Mathf.Clamp(
            level,
            1,
            MaxBoosterLevel
        );

        return BaseDuration +
               (level - 1) * DurationPerLevel;
    }

    // =========================
    // MAGNET AREA
    // =========================

    public static float GetMagnetArea(int level)
    {
        level = Mathf.Clamp(
            level,
            1,
            MaxBoosterLevel
        );

        return BaseMagnetArea +
               (level - 1) * AreaPerLevel;
    }

    public static float ShieldDuration =>
        GetBoosterDuration(ShieldLevel);

    public static float MagnetDuration =>
        GetBoosterDuration(MagnetLevel);

    public static float MagnetArea =>
        GetMagnetArea(MagnetLevel);

    // =========================
    // UPGRADE PRICE
    // =========================

    public static int GetUpgradePrice(int level)
    {
        if (level < 1 || level >= MaxBoosterLevel)
            return 0;

        return upgradePrices[level - 1];
    }

    // =========================
    // UPGRADE SHIELD
    // =========================

    public static bool UpgradeShield()
    {
        int level = ShieldLevel;

        if (level >= MaxBoosterLevel)
            return false;

        int price = GetUpgradePrice(level);

        if (TotalCoins < price)
            return false;

        // Trừ Coins
        PlayerPrefs.SetInt(
            TotalCoinsKey,
            TotalCoins - price
        );

        // Tăng Level
        PlayerPrefs.SetInt(
            ShieldLevelKey,
            level + 1
        );

        SaveData();

        Debug.Log(
            "[PlayerData] Shield upgraded to Level " +
            ShieldLevel
        );

        return true;
    }

    // =========================
    // UPGRADE MAGNET
    // =========================

    public static bool UpgradeMagnet()
    {
        int level = MagnetLevel;

        if (level >= MaxBoosterLevel)
            return false;

        int price = GetUpgradePrice(level);

        if (TotalCoins < price)
            return false;

        // Trừ Coins
        PlayerPrefs.SetInt(
            TotalCoinsKey,
            TotalCoins - price
        );

        // Tăng Level
        PlayerPrefs.SetInt(
            MagnetLevelKey,
            level + 1
        );

        SaveData();

        Debug.Log(
            "[PlayerData] Magnet upgraded to Level " +
            MagnetLevel
        );

        return true;
    }

    // =========================
    // NORMAL LEVEL BEST SCORE
    // =========================

    public static void UpdateBestScore(int score)
    {
        if (score > BestScore)
        {
            PlayerPrefs.SetInt(
                BestScoreKey,
                score
            );

            SaveData();
        }
    }

    // =========================
    // ENDLESS BEST SCORE
    // =========================

    public static void UpdateEndlessBestScore(int score)
    {
        if (score > EndlessBestScore)
        {
            PlayerPrefs.SetInt(
                EndlessBestScoreKey,
                score
            );

            SaveData();

            Debug.Log(
                "[PlayerData] New Endless Best Score: " +
                EndlessBestScore
            );
        }
    }

    // =========================
    // GET BEST SCORE BY MODE
    // =========================

    public static int GetBestScore(bool isEndless)
    {
        return isEndless
            ? EndlessBestScore
            : BestScore;
    }

    // =========================
    // UPDATE BEST SCORE BY MODE
    // =========================

    public static void UpdateBestScore(
        int score,
        bool isEndless)
    {
        if (isEndless)
        {
            UpdateEndlessBestScore(score);
        }
        else
        {
            UpdateBestScore(score);
        }
    }

    // =========================
    // SAVE DATA
    // =========================

    private static void SaveData()
    {
        PlayerPrefs.Save();

        OnDataChanged?.Invoke();
    }
}
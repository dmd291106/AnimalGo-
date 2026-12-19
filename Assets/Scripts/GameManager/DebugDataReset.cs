
using UnityEngine;

public class DebugDataReset : MonoBehaviour
{
#if UNITY_EDITOR

    [ContextMenu("Reset All Player Data")]
    public void ResetAllData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("All Player Data Reset!");
    }

    [ContextMenu("Add 500000 Coins")]
    public void AddTestCoins()
    {
        PlayerData.AddCoins(500000);

        Debug.Log("Total Coins: " + PlayerData.TotalCoins);
    }

    [ContextMenu("Add 100 Diamonds")]
    public void AddTestDiamonds()
    {
        PlayerData.AddDiamonds(100);

        Debug.Log("Total Diamonds: " + PlayerData.TotalDiamonds);
    }

    [ContextMenu("Reset Booster Levels")]
    public void ResetBoosterLevels()
    {
        PlayerPrefs.DeleteKey("ShieldLevel");
        PlayerPrefs.DeleteKey("MagnetLevel");

        PlayerPrefs.Save();

        Debug.Log("Booster Levels Reset!");
    }

#endif
}

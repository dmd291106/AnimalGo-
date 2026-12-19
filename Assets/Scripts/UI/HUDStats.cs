using UnityEngine;
using TMPro;

public class HUDStats : MonoBehaviour
{
    [Header("HUD References")]
    public TMP_Text scoreText;
    public TMP_Text coinText;

    private void LateUpdate()
    {
        if (RunStats.Instance == null) return;

        scoreText.text = RunStats.Instance.Score.ToString();

        coinText.text = RunStats.Instance.Coins.ToString();
    }
}
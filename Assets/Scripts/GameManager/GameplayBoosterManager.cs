
using UnityEngine;

public class GameplayBoosterManager : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerShield playerShield;
    [SerializeField] private PlayerMagnet playerMagnet;

    [Header("Runtime")]
    [SerializeField] private bool shieldSelected;
    [SerializeField] private bool magnetSelected;
    [SerializeField] private bool hasActivated;

    private void Start()
    {
        shieldSelected = BoosterSelection.ShieldSelected;
        magnetSelected = BoosterSelection.MagnetSelected;

        hasActivated = false;

        // Reset để không sử dụng lại ở lượt chơi sau
        BoosterSelection.Reset();
    }

    private void Update()
    {
        if (hasActivated)
            return;

        if (playerController == null)
            return;

        if (!playerController.isGameStarted)
            return;

        if (playerController.isGameOver ||
            playerController.isLevelCompleted ||
            Time.timeScale == 0f)
            return;

        ActivateSelectedBoosters();
    }

    private void ActivateSelectedBoosters()
    {
        if (hasActivated)
            return;

        hasActivated = true;

        // SHIELD
        if (shieldSelected &&
            playerShield != null &&
            playerShield.isActiveAndEnabled)
        {
            if (PlayerData.UseShield())
            {
                playerShield.shieldDuration =
                    PlayerData.ShieldDuration;

                playerShield.ActivateShield();

                Debug.Log(
                    "[GameplayBooster] Shield activated"
                );
            }
        }

        // MAGNET
        if (magnetSelected &&
            playerMagnet != null &&
            playerMagnet.isActiveAndEnabled)
        {
            if (PlayerData.UseMagnet())
            {
                playerMagnet.magnetDuration =
                    PlayerData.MagnetDuration;

                playerMagnet.magnetRadius =
                    PlayerData.MagnetArea;

                playerMagnet.ActivateMagnet();

                Debug.Log(
                    "[GameplayBooster] Magnet activated"
                );
            }
        }
    }
}

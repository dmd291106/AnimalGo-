using UnityEngine;

public class ObstacleRow : MonoBehaviour
{
    [Header("3 điểm spawn: Left, Center, Right")]
    public Transform[] lanePoints;

    [Header("Prefabs chướng ngại vật tĩnh")]
    public GameObject jumpObstaclePrefab;
    public GameObject slideObstaclePrefab;

    [Header("Prefabs xe chạy ngược chiều")]
    public GameObject[] movingCarPrefabs;

    [Header("Prefabs cụm xu")]
    public GameObject straightCoinPrefab;
    public GameObject jumpCoinPrefab;
    public GameObject slideCoinPrefab;

    [Header("Prefabs Booster")]
    public GameObject[] boosterPrefabs;

    [Range(0f, 1f)]
    public float boosterSpawnChance = 0.05f;

    [Header("Spawn Settings")]

    [Range(0f, 1f)]
    public float obstacleSpawnChance = 0.7f;

    [Range(0f, 1f)]
    public float carRowChance = 0.25f;

    [Range(0f, 1f)]
    public float coinSpawnChance = 0.6f;

    [Range(0f, 1f)]
    public float slideCoinSpawnChance = 0.6f;

    public void SpawnObstaclesAndCoins()
    {
        if (lanePoints == null ||
            lanePoints.Length == 0) return;

        int safeLane = Random.Range(
            0, lanePoints.Length
        );

        bool isCarRow =
            lanePoints.Length > 1 &&
            movingCarPrefabs != null &&
            movingCarPrefabs.Length > 0 &&
            Random.value <= carRowChance;

        if (isCarRow)
        {
            SpawnCarRow(safeLane);
        }
        else
        {
            SpawnStaticObstacleRow(safeLane);
        }
    }

    private void SpawnCarRow(int safeLane)
    {
        int carLane = (
            safeLane +
            Random.Range(1, lanePoints.Length)
        ) % lanePoints.Length;

        SpawnRandom(
            movingCarPrefabs,
            lanePoints[carLane]
        );

        SpawnSafeLaneReward(lanePoints[safeLane]);
    }

    private void SpawnStaticObstacleRow(int safeLane)
    {
        for (int i = 0; i < lanePoints.Length; i++)
        {
            // Làn an toàn
            if (i == safeLane)
            {
                SpawnSafeLaneReward(lanePoints[i]);
                continue;
            }

            // Các làn có chướng ngại vật
            if (Random.value <= obstacleSpawnChance)
            {
                bool spawnJumpObstacle =
                    Random.value < 0.5f;

                // ===== OBSTACLE 01 =====
                if (spawnJumpObstacle &&
                    jumpObstaclePrefab != null)
                {
                    Instantiate(
                        jumpObstaclePrefab,
                        lanePoints[i].position,
                        lanePoints[i].rotation,
                        lanePoints[i]
                    );

                    // Sinh CoinJump phía trên vật cản
                    if (jumpCoinPrefab != null &&
                        Random.value <= coinSpawnChance)
                    {
                        Instantiate(
                            jumpCoinPrefab,
                            lanePoints[i].position,
                            lanePoints[i].rotation,
                            lanePoints[i]
                        );
                    }
                }

                // ===== OBSTACLE 02 =====
                else if (slideObstaclePrefab != null)
                {
                    Instantiate(
                        slideObstaclePrefab,
                        lanePoints[i].position,
                        lanePoints[i].rotation,
                        lanePoints[i]
                    );

                    // Sinh CoinSlide phía dưới vật cản
                    if (slideCoinPrefab != null &&
                        Random.value <= slideCoinSpawnChance)
                    {
                        Instantiate(
                            slideCoinPrefab,
                            lanePoints[i].position,
                            lanePoints[i].rotation,
                            lanePoints[i]
                        );
                    }
                }
            }
        }
    }

    private void SpawnSafeLaneReward(Transform point)
    {
        // Ưu tiên sinh Booster
        if (boosterPrefabs != null &&
            boosterPrefabs.Length > 0 &&
            Random.value <= boosterSpawnChance)
        {
            SpawnRandom(boosterPrefabs, point);
            return;
        }

        // Sinh CoinLine ở làn an toàn
        if (straightCoinPrefab != null &&
            Random.value <= coinSpawnChance)
        {
            Instantiate(
                straightCoinPrefab,
                point.position,
                point.rotation,
                point
            );
        }
    }

    private void SpawnRandom(
        GameObject[] prefabs,
        Transform point)
    {
        int index = Random.Range(0, prefabs.Length);

        if (prefabs[index] == null) return;

        Instantiate(
            prefabs[index],
            point.position,
            point.rotation,
            point
        );
    }
}
using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    [Header("Prefab đoạn đường xuất phát")]
    public GameObject originRoadPrefab;

    [Header("Prefab đoạn đường lặp lại")]
    public GameObject longRoadPrefab;

    [Header("Tham chiếu Player")]
    public Transform playerTransform;

    [Header("Thông số sinh đường")]
    public float tileLength = 38f;
    public int tilesOnScreen = 3;

    [Header("Thông số sinh vật cản")]
    public float obstacleSpawnDistance = 20f;

    private float zSpawn = 0f;

    private List<GameObject> activeTiles =
        new List<GameObject>();

    private List<ObstacleRow> pendingRows =
        new List<ObstacleRow>();

    void Start()
    {
        for (int i = 0; i < tilesOnScreen; i++)
        {
            SpawnTile(isOrigin: i == 0);
        }

        UpdateObstacleSpawning();
    }

    void Update()
    {
        if (playerTransform == null)
            return;

        if (playerTransform.position.z - 45f >
            zSpawn - (tilesOnScreen * tileLength))
        {
            SpawnTile(isOrigin: false);
            DeleteOldestTile();
        }

        UpdateObstacleSpawning();
    }

    private void SpawnTile(bool isOrigin)
    {
        GameObject prefabToSpawn =
            (isOrigin && originRoadPrefab != null)
            ? originRoadPrefab
            : longRoadPrefab;

        GameObject tile = Instantiate(
            prefabToSpawn,
            Vector3.forward * zSpawn,
            Quaternion.identity
        );

        activeTiles.Add(tile);

        if (!isOrigin)
        {
            ObstacleRow[] rows =
                tile.GetComponentsInChildren<ObstacleRow>();

            foreach (ObstacleRow row in rows)
            {
                pendingRows.Add(row);
            }
        }

        zSpawn += tileLength;
    }

    private void UpdateObstacleSpawning()
    {
        if (playerTransform == null)
            return;

        for (int i = pendingRows.Count - 1; i >= 0; i--)
        {
            ObstacleRow row = pendingRows[i];

            if (row == null)
            {
                pendingRows.RemoveAt(i);
                continue;
            }

            float distance =
                row.transform.position.z -
                playerTransform.position.z;

            if (distance < 0f)
            {
                pendingRows.RemoveAt(i);
                continue;
            }

            if (distance <= obstacleSpawnDistance)
            {
                row.SpawnObstaclesAndCoins();

                pendingRows.RemoveAt(i);
            }
        }
    }

    private void DeleteOldestTile()
    {
        if (activeTiles.Count == 0)
            return;

        GameObject oldestTile = activeTiles[0];

        pendingRows.RemoveAll(row =>
            row == null ||
            row.transform.IsChildOf(oldestTile.transform)
        );

        Destroy(oldestTile);
        activeTiles.RemoveAt(0);
    }
}
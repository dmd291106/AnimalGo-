using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    [Header("Pickup VFX")]
    [SerializeField] private GameObject coinPickupVFX;

    private Transform magnetTarget;
    private float attractionSpeed;
    private bool isAttracted;
    private bool isCollected;

    private void Update()
    {
        if (!isAttracted || magnetTarget == null)
            return;

        // Di chuyển Coin về phía Player
        transform.position = Vector3.MoveTowards(
            transform.position,
            magnetTarget.position,
            attractionSpeed * Time.deltaTime
        );

        // Thu thập khi Coin đến gần mục tiêu
        if (Vector3.Distance(
            transform.position,
            magnetTarget.position) <= 0.15f)
        {
            CollectCoin();
        }
    }

    public void StartAttraction(
        Transform target, float speed)
    {
        if (isCollected || isAttracted)
            return;

        magnetTarget = target;
        attractionSpeed = speed;
        isAttracted = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CollectCoin();
        }
    }

    private void CollectCoin()
    {
        // Tránh thu thập nhiều lần
        if (isCollected) return;

        isCollected = true;

        // Phát âm thanh
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayCoinSFX();
        }

        // Cộng Coin
        if (RunStats.Instance != null)
        {
            RunStats.Instance.AddCoin();
        }

        // Phát hiệu ứng nhặt Coin
        PlayPickupVFX();

        // Tắt Coin để tái sử dụng
        gameObject.SetActive(false);
    }

    private void PlayPickupVFX()
    {
        if (coinPickupVFX == null)
            return;

        Instantiate(
            coinPickupVFX,
            transform.position,
            Quaternion.identity
        );
    }

    private void OnEnable()
    {
        // Reset trạng thái khi tái sử dụng Coin
        isAttracted = false;
        isCollected = false;
        magnetTarget = null;
    }
}
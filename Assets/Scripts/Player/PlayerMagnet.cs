using UnityEngine;

public class PlayerMagnet : MonoBehaviour
{
    [Header("Magnet Settings")]
    public float magnetRadius = 5f;
    public float magnetDuration = 10f;
    public float attractionSpeed = 20f;

    [Header("References")]
    public LayerMask coinLayer;
    public Transform magnetTarget;

    public bool IsActive { get; private set; }
    public float RemainingTime { get; private set; }

    public float NormalizedDuration =>
        magnetDuration > 0
        ? Mathf.Clamp01(RemainingTime / magnetDuration)
        : 0f;

    private Collider[] coinBuffer = new Collider[128];

    private void Awake()
    {
        magnetDuration = PlayerData.MagnetDuration;
        magnetRadius = PlayerData.MagnetArea;
    }

    private void Update()
    {
        if (!IsActive) return;

        RemainingTime -= Time.deltaTime;

        if (RemainingTime <= 0f)
        {
            IsActive = false;
            RemainingTime = 0f;
            return;
        }

        AttractCoins();
    }

    public void ActivateMagnet()
    {
        IsActive = true;
        RemainingTime = magnetDuration;

        // Phát SFX kích hoạt Booster
        SFXManager.Instance?.PlayBoosterActivate();
    }

    private void AttractCoins()
    {
        Transform target = magnetTarget != null
            ? magnetTarget : transform;

        int count = Physics.OverlapSphereNonAlloc(
            target.position,
            magnetRadius,
            coinBuffer,
            coinLayer,
            QueryTriggerInteraction.Collide
        );

        for (int i = 0; i < count; i++)
        {
            CoinCollect coin = coinBuffer[i]
                .GetComponentInParent<CoinCollect>();

            if (coin != null)
            {
                coin.StartAttraction(
                    target,
                    attractionSpeed
                );
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsActive
            ? Color.green : Color.cyan;

        Vector3 center = magnetTarget != null
            ? magnetTarget.position
            : transform.position;

        Gizmos.DrawWireSphere(center, magnetRadius);
    }
}
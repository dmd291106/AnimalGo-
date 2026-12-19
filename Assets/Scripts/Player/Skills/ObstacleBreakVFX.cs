using UnityEngine;

public class ObstacleBreakVFX : MonoBehaviour
{
    [Header("VFX Settings")]
    [SerializeField] private float lifeTime = 1.2f;
    [SerializeField] private bool debugVFX = true;

    private ParticleSystem[] particles;

    private void Awake()
    {
        particles =
            GetComponentsInChildren<ParticleSystem>(true);
    }

    private void Start()
    {
        PlayVFX();

        Destroy(gameObject, lifeTime);
    }

    private void PlayVFX()
    {
        if (particles == null || particles.Length == 0)
        {
            if (debugVFX)
            {
                Debug.LogWarning(
                    "[Break VFX] No Particle Systems found!"
                );
            }

            return;
        }

        foreach (ParticleSystem ps in particles)
        {
            if (ps == null)
                continue;

            // Kich hoat Particle System neu dang bi tat
            if (!ps.gameObject.activeSelf)
            {
                ps.gameObject.SetActive(true);
            }

            // Xoa cac hat cu
            ps.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            // Phat hieu ung
            ps.Play(false);

            if (debugVFX)
            {
                Debug.Log(
                    "[Break VFX] Playing: " + ps.name
                );
            }
        }
    }
}

using UnityEngine;

public class BoosterPickup : MonoBehaviour
{
    public enum BoosterType
    {
        Magnet,
        Shield
    }

    public BoosterType boosterType;

    private bool isCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;
        if (!other.CompareTag("Player")) return;

        switch (boosterType)
        {
            case BoosterType.Magnet:

                PlayerMagnet magnet =
                    other.GetComponentInParent<PlayerMagnet>();

                if (magnet == null) return;

                magnet.ActivateMagnet();
                break;

            case BoosterType.Shield:

                PlayerShield shield =
                    other.GetComponentInParent<PlayerShield>();

                if (shield == null) return;

                shield.ActivateShield();
                break;
        }

        isCollected = true;
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        isCollected = false;
    }
}

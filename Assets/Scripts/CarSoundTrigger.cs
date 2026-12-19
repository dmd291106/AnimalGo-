using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class CarSoundTrigger : MonoBehaviour
{
    [Header("FMOD Event")]
    public EventReference carPassEvent;

    private bool hasPlayed = false;

    private void OnEnable()
    {
        // Reset mỗi lần xe được bật lại (hỗ trợ Object Pooling)
        hasPlayed = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasPlayed) return;

        if (other.CompareTag("Player"))
        {
            hasPlayed = true;
            PlayCarSound();
        }
    }

    private void PlayCarSound()
    {
        if (carPassEvent.IsNull) return;

        EventInstance carInstance = RuntimeManager.CreateInstance(carPassEvent);
        // Gắn theo Transform của xe cha (transform.parent) để âm thanh 3D chạy đúng theo vị trí chiếc xe
        Transform carTransform = transform.parent != null ? transform.parent : transform;
        carInstance.set3DAttributes(RuntimeUtils.To3DAttributes(carTransform));
        carInstance.start();
        carInstance.release();
    }
}
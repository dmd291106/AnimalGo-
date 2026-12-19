using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("FMOD Event")]
    [SerializeField] private EventReference bgmEvent;
    private EventInstance bgmInstance;

    private float minSpeed = 5f;
    private float maxSpeed = 18f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        bgmInstance = RuntimeManager.CreateInstance(bgmEvent);
        bgmInstance.start();
    }

    public void InitSpeedRange(float start, float max)
    {
        minSpeed = start;
        maxSpeed = max;
    }

    public void SetMusicSpeed(float currentPlayerSpeed)
    {
        float speedRatio = Mathf.InverseLerp(minSpeed, maxSpeed, currentPlayerSpeed);
        bgmInstance.setParameterByName("Speed", speedRatio);
    }

    public void StopMusic()
    {
        bgmInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }

    private void OnDestroy()
    {
        bgmInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        bgmInstance.release();
    }
}
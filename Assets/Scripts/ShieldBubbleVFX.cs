using UnityEngine;

public class ShieldBubbleVFX : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AnimalSkill animalSkill;

    [Header("Normal Shield")]
    [SerializeField] private float normalHeight = 0.35f;
    [SerializeField] private float normalScale = 1f;

    [Header("Roll Shield")]
    [SerializeField] private float rollHeight = 0.65f;
    [SerializeField] private float rollScale = 1.15f;

    [Header("Transition")]
    [SerializeField] private float smoothSpeed = 12f;

    private void Awake()
    {
        if (animalSkill == null)
        {
            animalSkill = GetComponentInParent<AnimalSkill>();
        }
    }

    private void OnEnable()
    {
        UpdateShield(true);
    }

    private void LateUpdate()
    {
        UpdateShield(false);
    }

    private void UpdateShield(bool instant)
    {
        bool isRolling = animalSkill != null
                         && animalSkill.IsActive;

        float targetHeight = isRolling
            ? rollHeight : normalHeight;

        float targetScale = isRolling
            ? rollScale : normalScale;

        Vector3 targetPosition =
            new Vector3(0f, targetHeight, 0f);

        Vector3 targetSize =
            Vector3.one * targetScale;

        float t = instant ? 1f :
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            t
        );

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetSize,
            t
        );
    }
}
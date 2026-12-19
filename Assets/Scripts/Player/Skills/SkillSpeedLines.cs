using UnityEngine;
using UnityEngine.UI;

public class SkillSpeedLines : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AnimalSkill animalSkill;
    [SerializeField] private Image speedLinesImage;

    [Header("Fade Settings")]
    [SerializeField, Range(0f, 1f)]
    private float maxAlpha = 0.4f;

    [SerializeField] private float fadeSpeed = 5f;

    [Header("Animation Settings")]
    [SerializeField] private float animationSpeed = 2.5f;
    [SerializeField] private float minScale = 1f;
    [SerializeField] private float maxScale = 1.35f;

    private RectTransform rectTransform;
    private float currentAlpha;
    private float animationTime;

    private void Awake()
    {
        if (speedLinesImage == null)
            speedLinesImage = GetComponent<Image>();

        rectTransform = speedLinesImage.rectTransform;
        speedLinesImage.raycastTarget = false;

        currentAlpha = 0f;
        SetAlpha(0f);
    }

    private void Update()
    {
        bool isActive = animalSkill != null
                        && animalSkill.IsActive;

        float targetAlpha = isActive ? maxAlpha : 0f;

        currentAlpha = Mathf.MoveTowards(
            currentAlpha,
            targetAlpha,
            fadeSpeed * Time.deltaTime
        );

        if (currentAlpha > 0.001f)
        {
            animationTime += Time.deltaTime
                             * animationSpeed;

            float progress = Mathf.Repeat(
                animationTime, 1f
            );

            float scale = Mathf.Lerp(
                minScale,
                maxScale,
                progress
            );

            rectTransform.localScale =
                new Vector3(scale, scale, 1f);

            float pulse = Mathf.Sin(
                progress * Mathf.PI
            );

            SetAlpha(currentAlpha * pulse);
        }
        else
        {
            animationTime = 0f;
            rectTransform.localScale = Vector3.one;
            SetAlpha(0f);
        }
    }

    private void SetAlpha(float alpha)
    {
        if (speedLinesImage == null)
            return;

        Color color = speedLinesImage.color;
        color.a = alpha;
        speedLinesImage.color = color;
    }

    private void OnDisable()
    {
        currentAlpha = 0f;
        animationTime = 0f;

        if (rectTransform != null)
            rectTransform.localScale = Vector3.one;

        SetAlpha(0f);
    }
}
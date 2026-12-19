using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class AnimalSkillUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AnimalSkill skill;

    [SerializeField] private Image icon;
    [SerializeField] private Image chargeRing;
    [SerializeField] private Image durationRing;
    [SerializeField] private TMP_Text chargeText;

    [Header("Icon Colors")]
    [SerializeField]
    private Color chargingColor =
        new Color(0.55f, 0.55f, 0.55f, 1f);

    [SerializeField]
    private Color readyColor = Color.white;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(ActivateSkill);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(ActivateSkill);
    }

    private void ActivateSkill()
    {
        if (skill != null)
        {
            skill.Activate();
        }
    }

    private void LateUpdate()
    {
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (skill == null || skill.Data == null)
        {
            button.interactable = false;
            return;
        }

        bool active = skill.IsActive;
        bool ready = skill.IsReady;

        button.interactable = skill.CanActivate;

        if (icon != null)
        {
            if (icon.sprite != skill.Data.skillIcon)
            {
                icon.sprite = skill.Data.skillIcon;
            }

            icon.color = active || ready
                ? readyColor
                : chargingColor;
        }

        if (chargeRing != null)
        {
            chargeRing.gameObject.SetActive(!active);
            chargeRing.fillAmount = skill.ChargeRatio;
        }

        if (durationRing != null)
        {
            durationRing.gameObject.SetActive(active);
            durationRing.fillAmount = skill.DurationRatio;
        }

        if (chargeText == null)
            return;

        if (active)
        {
            chargeText.SetText(
                "{0:0.0}s",
                skill.Remaining
            );
        }
        else if (ready)
        {
            chargeText.text = "READY!";
        }
        else
        {
            chargeText.SetText(
                "{0:0}/{1:0}",
                skill.Charge,
                skill.RequiredCoins
            );
        }
    }

    public void SetSkill(AnimalSkill newSkill)
    {
        skill = newSkill;
        RefreshUI();
    }
}
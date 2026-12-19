using UnityEngine;

[CreateAssetMenu(
    fileName = "NewAnimalSkill",
    menuName = "Animal Go/Animal Skill Data"
)]
public class AnimalSkillData : ScriptableObject
{
    [Header("Skill Information")]
    public string skillName;

    [TextArea(2, 4)]
    public string description;

    public Sprite skillIcon;

    [Header("Charge Settings")]
    [Min(1)]
    public int requiredCoins = 100;

    [Header("Duration Settings")]
    [Min(0.1f)]
    public float duration = 7.5f;

    [Header("Movement Effects")]
    [Min(1f)]
    public float speedMultiplier = 1.25f;

    [Min(1f)]
    public float jumpMultiplier = 1f;

    [Header("Protection Effects")]
    public bool isInvincible = true;

    [Header("Control Settings")]
    public bool allowJump = false;
    public bool allowSlide = false;
    public bool allowLaneChange = true;

    [Header("Charge During Skill")]
    public bool allowChargeWhileActive = false;
}
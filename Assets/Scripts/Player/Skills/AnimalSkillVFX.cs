using UnityEngine;

public class AnimalSkillVFX : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AnimalSkill animalSkill;
    [SerializeField] private CharacterController controller;

    [Header("Speed Trail")]
    [SerializeField] private TrailRenderer[] speedTrails;

    [Header("Ground Dust")]
    [SerializeField] private ParticleSystem groundDust;

    private bool wasActive;

    private void Awake()
    {
        if (animalSkill == null)
            animalSkill = GetComponentInParent<AnimalSkill>();

        if (controller == null)
            controller = GetComponentInParent<CharacterController>();

        SetTrail(false);

        if (groundDust != null)
        {
            groundDust.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    private void LateUpdate()
    {
        bool isActive =
            animalSkill != null &&
            animalSkill.IsActive;

        if (isActive != wasActive)
        {
            SetTrail(isActive);
            wasActive = isActive;
        }

        UpdateGroundDust(isActive);
    }

    private void SetTrail(bool active)
    {
        if (speedTrails == null)
            return;

        foreach (TrailRenderer trail in speedTrails)
        {
            if (trail == null)
                continue;

            if (active)
                trail.Clear();

            trail.emitting = active;
        }
    }

    private void UpdateGroundDust(bool skillActive)
    {
        if (groundDust == null)
            return;

        bool shouldEmit =
            skillActive &&
            controller != null &&
            controller.isGrounded;

        if (shouldEmit)
        {
            if (!groundDust.isEmitting)
                groundDust.Play(true);
        }
        else
        {
            if (groundDust.isEmitting)
            {
                groundDust.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }
    }

    private void OnDisable()
    {
        SetTrail(false);
        wasActive = false;

        if (speedTrails != null)
        {
            foreach (TrailRenderer trail in speedTrails)
            {
                if (trail != null)
                    trail.Clear();
            }
        }

        if (groundDust != null)
        {
            groundDust.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }
}
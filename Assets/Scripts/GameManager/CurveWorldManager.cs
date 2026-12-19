using UnityEngine;

public class CurvedWorldManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Material[] curvedMaterials;

    [Header("Curve Settings")]
    [SerializeField] private float curveStrength = 0.005f;
    [SerializeField] private float curveStartDistance = 10f;

    private static readonly int PlayerPositionID =
        Shader.PropertyToID("_PlayerPosition");

    private static readonly int CurveStrengthID =
        Shader.PropertyToID("_CurveStrength");

    private static readonly int CurveStartDistanceID =
        Shader.PropertyToID("_CurveStartDistance");

    private void LateUpdate()
    {
        if (player == null || curvedMaterials == null)
            return;

        foreach (Material mat in curvedMaterials)
        {
            if (mat == null)
                continue;

            mat.SetVector(PlayerPositionID, player.position);
            mat.SetFloat(CurveStrengthID, curveStrength);
            mat.SetFloat(CurveStartDistanceID, curveStartDistance);
        }
    }
}

using UnityEngine;

public class BoosterAnimation : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 90f;

    [Header("Floating")]
    public float floatHeight = 0.2f;
    public float floatSpeed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // Xoay quanh trục Y
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );

        // Chuyển động lên xuống
        float offset = Mathf.Sin(
            Time.time * floatSpeed
        ) * floatHeight;

        transform.localPosition =
            startPosition + Vector3.up * offset;
    }
}

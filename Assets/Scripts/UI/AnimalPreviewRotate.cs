using UnityEngine;

public class AnimalPreviewRotate : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 25f;

    private void Update()
    {
        transform.Rotate(
            Vector3.up,
            rotateSpeed * Time.unscaledDeltaTime,
            Space.World
        );
    }
}
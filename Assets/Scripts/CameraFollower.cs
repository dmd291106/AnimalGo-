using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 10f;
    public bool followJumpY = false;

    private Vector3 offset = new Vector3(0, 2.5f, -7);
 
    void Start()
    {
        if (target == null)
        {
            offset = transform.position - target.position;
        }
    }


    void LateUpdate()
    {
        float targetX = Mathf.Lerp(transform.position.x, target.position.x + offset.x, smoothSpeed * Time.deltaTime);
        float targetY = followJumpY ? (target.position.y + offset.y) : transform.position.y;
        float targetZ = target.position.z + offset.z;

        transform.position = new Vector3(targetX, targetY, targetZ);
    }
}

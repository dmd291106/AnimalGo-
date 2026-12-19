using UnityEngine;

public class CoinAnimation : MonoBehaviour
{
    public float rotateSpeed = 180f; // toc do xoay
    public float bobSpeed = 3f;// toc do len xuong
    public float bobHeight = 0.25f; // bien do

    private Vector3 startPos;
    
    void Start()
    {
        startPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up *  rotateSpeed * Time.deltaTime, Space.World); 

        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = new Vector3(transform.localPosition.x, newY, transform.localPosition.z);
    }
}

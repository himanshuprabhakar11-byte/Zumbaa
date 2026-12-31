using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ZGravity : MonoBehaviour
{
    public float gravityZ = -9.8f;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        rb.AddForce(new Vector3(0f, -9.8f, gravityZ), ForceMode.Acceleration);
    }
}

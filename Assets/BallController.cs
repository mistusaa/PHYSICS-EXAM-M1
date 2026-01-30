using UnityEngine;
using UnityEngine.UI; // For Score/Lives later

public class BallController : MonoBehaviour
{
    private Rigidbody rb;
    public float pushForce = 500f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Get Input (WASD or Arrow Keys)
        float moveH = Input.GetAxis("Horizontal");
        float moveV = Input.GetAxis("Vertical");

        // Direction of the force
        Vector3 forceDirection = new Vector3(moveH, 0, moveV);

        // Apply Force (Newton's 2nd Law: F = ma)
        // ForceMode.Force uses the mass of the object automatically
        rb.AddForce(forceDirection * pushForce * Time.deltaTime);
    }
}
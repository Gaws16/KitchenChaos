using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody),typeof(CapsuleCollider))]
public class PlayerJump : MonoBehaviour
{
    private Rigidbody rb;
    private CapsuleCollider capsule;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpBuffer = 1f;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponentInChildren<CapsuleCollider>();
    }


    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        
    }
    bool IsGrounded()
    {
        float rayLength = capsule.bounds.extents.y + jumpBuffer;
        return Physics.Raycast(transform.position, Vector3.down, rayLength);
    }

}

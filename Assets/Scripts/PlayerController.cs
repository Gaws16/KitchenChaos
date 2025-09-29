using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour

{
    private Rigidbody rb;
    [SerializeField]
    private float moveSpeed = 2.5f;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        //Prevent rotation on movement
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    
    private void FixedUpdate()
    {
        
        float moveX = 0f;
        float moveZ = 0f;
        float rotationSpeed = 0.4f;
        if (Keyboard.current.aKey.isPressed) moveX = -1f;
        if (Keyboard.current.dKey.isPressed) moveX = 1f;
        if(Keyboard.current.wKey.isPressed) moveZ = 1f;
        if (Keyboard.current.sKey.isPressed) moveZ = -1f;
        
        Vector3 direction = new Vector3(moveX, 0f, moveZ).normalized;
        Vector3 velocity = direction * moveSpeed;
        
        transform.forward = Vector3.Lerp(transform.forward, direction, rotationSpeed);
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
        
    }
}

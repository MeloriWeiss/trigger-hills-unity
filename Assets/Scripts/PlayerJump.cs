using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    private Rigidbody rb; // прыжок
    [SerializeField] private bool isGrounded;

    private void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // прыжок
    }

    private void Update()
    {
        Jump();
    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            isGrounded = false;
            rb.AddForce(new Vector3(0, 300, 0));
        }
    }
}

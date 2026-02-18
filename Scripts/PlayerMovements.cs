using UnityEngine;
using System.Collections.Generic;
using System;

public class PlayerMovements : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpForce = 350f;


    public event EventHandler OnJump;


    private Rigidbody2D rb;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && Player.Instance.IsGrounded())
        {
            OnJump?.Invoke(this, EventArgs.Empty);
            rb.linearVelocityY = 0;
            rb.AddForce(Vector2.up * jumpForce);
            Player.Instance.ClearParent();
        }

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(PlayerMovementInput() * speed, rb.linearVelocityY);
    }



    public void SetPlayerSpeed(float speed)
    {
        this.speed = speed;
    }
    public void SetPlayerJump(float jumpForce)
    {
        this.jumpForce = jumpForce;
    }


    private float PlayerMovementInput()
    {
        return Input.GetAxisRaw("Horizontal");
    }
}

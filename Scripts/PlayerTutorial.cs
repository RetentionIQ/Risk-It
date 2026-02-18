using UnityEngine;

public class PlayerTutorial : MonoBehaviour
{
    private Rigidbody2D rb;
    private float speed = 8f;
    private float jumpForce = 600f;

    private BoxCollider2D bc;

    [SerializeField] private LayerMask layerMask;

    private bool isGrounded;




    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();
    }


    [SerializeField] private float coyoteTime = 0.1f;
    private float lastGroundedTime;

    private void Update()
    {
        float angle = 0f;
        float distance = .1f;
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, bc.bounds.size, angle, Vector2.down, distance, layerMask);

        if (hit)
        {
            lastGroundedTime = Time.time;
        }

        if (Input.GetKey(KeyCode.Space) && Time.time - lastGroundedTime <= coyoteTime)
        {
            Jump();
        }
    }

    private void Jump()
    {
        rb.AddForce(Vector2.up * jumpForce);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(GetMovement(), rb.linearVelocityY);
    }

    private float GetMovement()
    {
        return Input.GetAxisRaw("Horizontal") * speed;
    }
}

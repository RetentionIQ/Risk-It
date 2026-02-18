using UnityEngine;

public class MovingTrap : MonoBehaviour
{

    [SerializeField] private bool onXAxis = true;

    private float speed = 5f;
    [SerializeField] private bool isRotatable = false;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private Transform maxRight , maxLeft;
    private Vector2 moveDir;


    private bool flip = false;

    private void Start()
    {
        moveDir = onXAxis ? Vector2.right : Vector2.up;
    }

    void Update()
    {
        if (onXAxis)
        {
            if (Vector2.Distance(transform.position, maxRight.position) <= .3f)
            {
                moveDir = Vector3.left;
            }
            if (Vector2.Distance(transform.position, maxLeft.position) <= .3f)
            {
                moveDir = Vector3.right;
            }

            transform.position += (Vector3)moveDir * speed * Time.deltaTime;

            if (flip && isRotatable)
            {
                if (Player.Instance == null)
                {
                    return;
                }

                Player.Instance.ClearParent();
                transform.rotation = Quaternion.Euler(0, 0, 0);


            }
            return;
        }

        
        if (Vector2.Distance(transform.position, maxRight.position) < .2f)
        {
            moveDir = Vector3.down;
        }
        if (Vector2.Distance(transform.position, maxLeft.position) < .2f)
        {
            moveDir = Vector3.up;
        }

        transform.position += (Vector3)moveDir * speed * Time.deltaTime;

        if (flip && isRotatable)
        {
            if (Player.Instance == null)
            {
                return;
            }
            Player.Instance.ClearParent();
            transform.rotation = Quaternion.Euler(0, 0, 0);


        }


    }

    public void FlipTheMovingTrap()
    {
        flip = true;
    }
}

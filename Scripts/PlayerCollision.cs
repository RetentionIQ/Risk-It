using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private Transform colliderCheckOrigine;

    [SerializeField] private LayerMask layerMask;
    public event EventHandler OnCollected;


    private bool isGrounded = true;

    private BoxCollider2D boxCollider;

    private float boxSizeY = .1f;
    private float distance = .2f;
    private float angle = 0f;

    private float timeBtwJump;
    private float timeMaxJump = 0.3f;
    

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();

    }

    void Update()
    {

	    RaycastHit2D hit = Physics2D.BoxCast(colliderCheckOrigine.position, new Vector2(boxCollider.bounds.size.x, boxSizeY), angle, Vector2.down, distance,layerMask);

        isGrounded = hit;




        if(hit &&  hit.transform.TryGetComponent(out MovingTrap movingTrap))
        {
            Player.Instance.SetPlayerParent(hit.transform);
        }
        else
        {
            Player.Instance.ClearParent();
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Biscuit biscuit))
        {
            biscuit.BiscuitCollected();
            OnCollected?.Invoke(this, EventArgs.Empty);

        }
        else if (collision.transform.TryGetComponent(out FlipObject flipObject))
        {
            flipObject.FlipTheMovingTrap();

        }
        else if (collision.transform.TryGetComponent(out ShowObject showObject))
        {
            showObject.ShowTheHiddenObject();
        }
        else if (collision.transform.TryGetComponent(out Trap trap))
        {
            //Colided with a trap
            Player.Instance.Die();
        }
        else if (collision.transform.TryGetComponent(out KeyCard keyCard))
        {
            keyCard.CollectKeyCard();
            OnCollected?.Invoke(this, EventArgs.Empty);
        }
        else if (collision.transform.TryGetComponent(out Door door))
        {
            if (door.canEnter)
            {
                BiscuitManager.Instance.AddBiscuit();
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.GetComponent<Trap>() != null)
        {
            Player.Instance.Die();
        }

    }

    public bool GetIsGrounded()
    {
        return isGrounded;
    }
}

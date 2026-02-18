using UnityEngine;
using System;


public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    [SerializeField] private GameObject deadEffect;

    private PlayerCollision playerCollision;
    private PlayerInventory playerInventory;
    private PlayerMovements playerMovements;

    public event EventHandler OnDead;

    private void Awake()
    {
        Instance = this;

        playerCollision = GetComponent<PlayerCollision>();
        playerMovements = GetComponent<PlayerMovements>();
        playerInventory = GetComponent<PlayerInventory>();

    }



    public PlayerCollision GetPlayerCollision()
    {
        return playerCollision;
    }

    public PlayerMovements GetPlayerMovements()
    {
        return playerMovements;
    }

    public PlayerInventory GetPlayerInventory()
    {
        return playerInventory;
    }

    public bool IsGrounded() => playerCollision.GetIsGrounded();

    public void SetPlayerParent(Transform parent)
    {
        transform.parent = parent;
    }
    public void ClearParent()
    {
        
        transform.parent = null;
    }

    public void Die()
    {
        Instantiate(deadEffect, transform.position, Quaternion.identity);
        OnDead?.Invoke(this, EventArgs.Empty);
        Destroy(gameObject);

    }

}

using UnityEngine;

public class KeyCard : MonoBehaviour
{
    public void CollectKeyCard()
    {
        Player.Instance.GetPlayerInventory().hasKey = true;
        Destroy(gameObject);
    }
}

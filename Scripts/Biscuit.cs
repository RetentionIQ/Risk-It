using UnityEngine;

public class Biscuit : MonoBehaviour
{
    public void BiscuitCollected()
    {
        BiscuitManager.Instance.BiscuitIsCollected();
        Destroy(gameObject);
    }
}

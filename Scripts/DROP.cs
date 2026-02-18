using UnityEngine;

public class DROP : MonoBehaviour
{
    private float timeToHide = 4f;
    private void Start()
    {
        Invoke("Hide", timeToHide);
    }


    void Hide()
    {
        gameObject.SetActive(false);
    }


}


using UnityEngine;

public class DROP : MonoBehaviour
{

    private void Start()
    {
        Invoke("Hide", 4);
    }


    void Hide()
    {
        gameObject.SetActive(false);
    }


}

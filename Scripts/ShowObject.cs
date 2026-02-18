using UnityEngine;

public class ShowObject : MonoBehaviour
{
    [SerializeField] private GameObject hidenObject;



    public void ShowTheHiddenObject()
    {
        hidenObject.SetActive(true);

    }
}

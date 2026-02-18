using UnityEngine;

public class Rotating : MonoBehaviour
{
    float speed = 300f;

    void Update()
    {
        transform.Rotate(new Vector3(0,0,speed * Time.deltaTime));
    }
}

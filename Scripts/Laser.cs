using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private GameObject laser;

    private float timeInBetween;
    [SerializeField] private float timeToActivate = 1f;

    void Start()
    {
        timeInBetween = timeToActivate;
    }

    // Update is called once per frame
    void Update()
    {
        if(timeInBetween <= 0)
        {
            laser.SetActive(!laser.activeSelf);
            timeInBetween = timeToActivate;
        }
        else
        {
            timeInBetween -= Time.deltaTime;
        }
    }
}

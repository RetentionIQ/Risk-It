using UnityEngine;

public class FlipObject : MonoBehaviour
{
    [SerializeField] private MovingTrap movingTrap;

    public void FlipTheMovingTrap() => movingTrap.FlipTheMovingTrap();
}

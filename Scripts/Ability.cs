using UnityEngine;

public abstract class Ability : MonoBehaviour
{
    public abstract string GetAbilityName();

    public virtual int GetAbilityPrice()
    {
        return 2;
    }

    public abstract void Activate();

}

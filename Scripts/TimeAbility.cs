using UnityEngine;

public class TimeAbility : Ability
{


    public override void Activate()
    {
        Timer.Instance.AddToTimeInBetween(60);
    }

    public override string GetAbilityName()
    {
        return "+60 Seconds";
    }

    public override int GetAbilityPrice()
    {
        return 3;
    }
}

using UnityEngine;

public class SpeedAbility : Ability
{
    public override void Activate()
    {
        Player.Instance.GetPlayerMovements().SetPlayerSpeed(12);
    }

    public override string GetAbilityName()
    {
        return "+SPEED";
    }

    public override int GetAbilityPrice()
    {
        return 2;
    }
}

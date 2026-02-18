using UnityEngine;

public class JumpAbility : Ability
{
    public override void Activate()
    {
        Player.Instance.GetPlayerMovements().SetPlayerJump(800);
    }

    public override string GetAbilityName()
    {
        return "+JumpForce";
    }
}

using UnityEngine;

public class ShieldBuff : PowerUpBase
{
    public override void ApplyEffect(Player player)
    {
        if(!IsEffectActive)
        {
            IsEffectActive = true;
            player.SetInvulnerablity(true);
        }
    }
}

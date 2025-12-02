using UnityEngine;

public class SpeedBoost : PowerUpBase
{
    public override void ApplyEffect(Player player)
    {
        if(!IsEffectActive)
        {
            IsEffectActive = true;
            player.SetMoveSpeed(player.MoveSpeed * 2);
        }
        
    }
}

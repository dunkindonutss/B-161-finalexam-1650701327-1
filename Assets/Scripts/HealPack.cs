using UnityEngine;

public class HealPack : PowerUpBase
{
    public override void ApplyEffect(Player player)
    {
        if(!IsEffectActive)
        {
            player.Heal(10);
            Debug.Log($"Heal Player 10 Hp");
        }
    }
}

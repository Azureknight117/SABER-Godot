using Godot;
using System;

public partial class PowerUpHeal : PickupBase
{
    [Export]
    public int healAmount = 1;


    public override void OnPickup(Player player)
    {
        player.Heal(healAmount);
    }
}

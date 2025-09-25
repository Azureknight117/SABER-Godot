using Godot;
using System;

public partial class PowerUpShield : PickupBase
{
	public override void OnPickup(Player player)
	{
		player.CreateShield();
	}
}

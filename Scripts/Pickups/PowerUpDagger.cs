using Godot;
using System;

public partial class PowerUpDagger : PickupBase
{
	public override void OnPickup(Player player)
	{
		player.CreateDagger();
	}
}

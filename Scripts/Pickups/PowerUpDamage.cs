using Godot;
using System;

public partial class PowerUpDamage : PickupBase
{
	[Export]
	private int buffAmount = 2;

	[Export]
	private float buffTime = 5f;

	public override void OnPickup(Player player)
	{
		player.BuffDamage(buffAmount, buffTime);
	}
}

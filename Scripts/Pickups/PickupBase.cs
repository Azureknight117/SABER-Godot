using Godot;
using System;

public partial class PickupBase : Area2D
{
	[Export]
	public float timeUp = 5f; //Seconds before deleting itself

	public void Start(Vector2 positon)
	{
		Position = positon;
		DestoryTime();
	}

	private async void DestoryTime()
	{
		await ToSignal(GetTree().CreateTimer(timeUp), SceneTreeTimer.SignalName.Timeout);
		QueueFree();
	}


	public void OnBodyEntered(Node2D collidee)
	{
		if (((CharacterBody2D)collidee).IsInGroup("Player"))
		{
			OnPickup((Player)collidee);
			QueueFree();
		}
	}

	public virtual void OnPickup(Player player)
	{

	}
}

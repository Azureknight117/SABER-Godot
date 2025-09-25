using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class EnemySpear : EnemyBase
{
	private Player playerRef;

	private Vector2 lastPlayerPosition = Vector2.Zero;

	private bool orbiting = false;
	private bool launching = false;

	[Export]
	public int launchSpeedMultiplier = 3;

	private Vector2 launchDirection;
	public override void _Ready()
	{
		base._Ready();
		playerRef = (Player)GetTree().GetNodesInGroup("Player")[0];
		orbiting = true;
		fireRate += rng.RandiRange(-behaviorVariation, behaviorVariation);
		fireCountdown = fireRate / 2;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		if (orbiting == true)
		{
			AimAtPlayer();
			OrbitPlayer(delta);
			fireCountdown -= delta;
			if (fireCountdown < 0)
			{
				orbiting = false;
				fireCountdown = fireRate + rng.RandiRange(0, behaviorVariation);
				launchDirection = (lastPlayerPosition - Position).Normalized();
				launchDirection *= (speed * launchSpeedMultiplier);
				launching = true;
				//launchDirection = Position.DirectionTo(lastPlayerPosition);
			}
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (launching)
		{
			LaunchAtPlayer(delta);
		}
	}


	private void AimAtPlayer()
	{
		if (playerRef != null)
		{
			lastPlayerPosition = playerRef.Position;
			//LookAt(lastPlayerPosition);

			float weight = .05f;

			Rotation = Mathf.LerpAngle(Rotation, (lastPlayerPosition - Position).Normalized().Angle(), weight);

		}
	}

	private void OrbitPlayer(double delta)
	{
		Vector2 target_direction = Position.DirectionTo(playerRef.Position);
		Vector2 movement = target_direction.Rotated((float)(Math.PI / 2));
		Velocity = movement * speed * (float)delta;
		MoveAndSlide();
	}

	private void LaunchAtPlayer(double delta)
	{
		if (Position.DistanceTo(lastPlayerPosition) > 10)
		{
			//launchDirection = (Position.DirectionTo(lastPlayerPosition));
			Velocity = launchDirection * (float)delta;
		}
		else
		{
			orbiting = true;
			launching = false;
		}
		var collision = MoveAndCollide(Velocity * (float)delta);

		if (collision != null)
		{
			if (((CharacterBody2D)collision.GetCollider()).IsInGroup("Player"))
			{
				collision.GetCollider().Call("HitWithKnockback", [damage, this]);
			}
		}

	}

	public override void Hit(int hitDamage)
	{
		base.Hit(hitDamage);
		base.TakeDamage(hitDamage);
	}

	public override void HitWithKnockback(int hit, Node2D collidee)
	{
		if (launching)
		{
			launching = false;
			orbiting = true;
		}

		base.KnockBack(collidee);
		Hit(hit);
	}

	public void HitShield(Node2D shield)
	{
		if (launching)
			HitWithKnockback(0, shield);
	}

	private void OnVisibilityNotifier2DScreenExited()
	{
		base.Die();
	}
}

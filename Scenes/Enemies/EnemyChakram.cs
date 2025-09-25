using Godot;
using System;
using System.ComponentModel.Design.Serialization;

public partial class EnemyChakram : EnemyBase
{
    [Export]
    Sprite2D image;

    [Export]
    float rotationSpeed = 5;

    public override void _Ready()
    {
        base._Ready();
        rng = new RandomNumberGenerator();

        Rotation = rng.RandiRange(0, 360);
        Velocity = new Vector2(1, 1);
    }


    public override void _Process(double delta)
    {
        base._Process(delta);
    }


    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        var collider = MoveAndCollide(Velocity * speed);
        image.Rotate(5 * (float)delta);

        if (collider != null)
        {
            Velocity = Velocity.Bounce(collider.GetNormal());
            try
            {
                if (((CharacterBody2D)collider.GetCollider()).IsInGroup("Player"))
                {
                    collider.GetCollider().Call("HitWithKnockback", [damage, this]);
                }
            }
            catch
            {

            }

        }
    }

    public void HitShield(Node2D shield)
    {
        Velocity = Velocity.Bounce(shield.GlobalPosition.Normalized());
    }

    public override void Hit(int hitDamage)
    {
        base.Hit(hitDamage);
        base.TakeDamage(hitDamage);
    }
}

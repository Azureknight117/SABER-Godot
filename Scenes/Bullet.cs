using Godot;
using System;

public partial class Bullet : CharacterBody2D
{
    [Export]
    public int speed = 750;

    public bool enemyBullet = false; //So Enemies don't get killed by enemy projectiles

    public int bulletDamage = 1;

    public void Start(Vector2 position, float direction, int damage = 1, int fireSpeed = 750, bool fromEnemy = true)
    {
        Rotation = direction;
        Position = position;
        speed = fireSpeed;
        Velocity = new Vector2(speed, 0).Rotated(Rotation);
        bulletDamage = damage;
        enemyBullet = fromEnemy;
    }

    public override void _PhysicsProcess(double delta)
    {
        var collision = MoveAndCollide(Velocity * (float)delta);
        if (collision != null)
        {
            if (collision.GetCollider().HasMethod("Hit"))
            {
                if (((CharacterBody2D)collision.GetCollider()).IsInGroup("Enemies") && !enemyBullet)
                {
                    collision.GetCollider().Call("Hit", bulletDamage);
                    Destroy();
                }
                else if (((CharacterBody2D)collision.GetCollider()).IsInGroup("Player") && enemyBullet)
                {
                    collision.GetCollider().Call("Hit", bulletDamage);
                    Destroy();
                }
                else
                {
                    //collision.GetCollider().Call("Hit");
                }

            }
        }
    }

    public void Hit()
    {

    }
    private void OnVisibilityNotifier2DScreenExited()
    {
        // Deletes the bullet when it exits the screen.
        Destroy();

    }

    public void HitShield(Node2D shield)
    {
        Destroy();
    }

    private void Destroy()
    {
        QueueFree();
    }
}

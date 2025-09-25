using Godot;
using System;

public partial class EnemyCrossbow : EnemyBase
{
    private Player playerRef;

    private Vector2 lastPlayerPosition = Vector2.Zero;

    [Export]
    public int bulletSpeed = 300;

    [Export]
    public PackedScene bullet;


    public override void _Ready()
    {
        base._Ready();
        playerRef = (Player)GetTree().GetNodesInGroup("Player")[0];
        fireRate += rng.RandiRange(0, behaviorVariation);
        fireCountdown = fireRate / 2; //Inital attack should come out faster (just not immediate)
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        AimAtPlayer();
        OrbitPlayer(delta);
        fireCountdown -= delta;
        if (fireCountdown < 0)
        {
            FireBullet();
            fireCountdown = fireRate;
        }
    }

    private void AimAtPlayer()
    {
        if (playerRef != null)
        {
            lastPlayerPosition = playerRef.Position;
            LookAt(lastPlayerPosition);
        }
    }

    private void OrbitPlayer(double delta)
    {
        Vector2 target_direction = Position.DirectionTo(playerRef.Position);
        Vector2 movement = target_direction.Rotated((float)(Math.PI / 2));
        Velocity = movement * speed * (float)delta;
        Position = new Vector2(
            x: Mathf.Clamp(Position.X, 10, screenSize.X - 10),
            y: Mathf.Clamp(Position.Y, 15, screenSize.Y - 15)
        );
        MoveAndSlide();
    }

    private void FireBullet()
    {
        var b = (Bullet)bullet.Instantiate();
        b.Start(GetNode<Node2D>("FirePoint").GlobalPosition, Rotation, damage, bulletSpeed);
        attackSfx.Play();
        GetTree().Root.AddChild(b);
    }
    public override void Hit(int hitDamage)
    {
        base.Hit(hitDamage);
        base.TakeDamage(hitDamage);
    }
}

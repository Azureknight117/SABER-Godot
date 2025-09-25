using Godot;
using System;

public partial class Dagger : Node2D
{

    [Export]
    public PackedScene bullet = GD.Load<PackedScene>("res://Scenes/bullet.tscn");

    public void Shoot(float rotation, int bulletDamage, int bulletSpeed)
    {
        var b = (Bullet)bullet.Instantiate();
        b.Start(GetNode<Node2D>("DaggerBulletSpawn").GlobalPosition, rotation, bulletDamage, bulletSpeed, false);
        GetTree().Root.AddChild(b);
    }

    public void Destroy()
    {
        QueueFree();
    }
}

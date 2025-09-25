using Godot;
using System;

public partial class Shield : Area2D
{



    private void OnBodyEntered(Node2D body)
    {
        GD.Print("Body entered");
        CharacterBody2D collision = (CharacterBody2D)body;
        if (collision.HasMethod("HitShield"))
        {
            collision.Call("HitShield", this);
        }
    }

    public void Destroy()
    {
        QueueFree();
    }
}

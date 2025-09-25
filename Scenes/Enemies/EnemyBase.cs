using Godot;
using System;

public partial class EnemyBase : CharacterBody2D
{

    public Vector2 screenSize;

    [Export]
    public int speed { get; set; } = 150;

    [Export]
    int maxHP = 1; //Amount of hits enemy can take before dying
    [Export]
    int currentHP = 1;

    [Export]
    public int damage = 1;

    [Export]
    public double fireRate = 2f;

    public RandomNumberGenerator rng;
    public int behaviorVariation = 3;

    [Export]
    public double fireCountdown = 0;

    [Export]
    public AnimationPlayer flashAnimation;

    public bool canMove = true;

    private Vector2 knockBack = Vector2.Zero;
    private bool canBeHit = true;

    private bool knockBacked = false;

    private Node2D knockBackSource;

    [Export]
    public AudioStreamPlayer2D attackSfx;

    [Export]
    public AudioStreamPlayer2D dieSfx;


    public override void _Ready()
    {
        currentHP = maxHP;
        screenSize = GetViewportRect().Size;
        rng = new RandomNumberGenerator();
        rng.Randomize();
    }

    public void Start(Vector2 position, float difficultyModifier = 0f)
    {
        Position = position;

        if (difficultyModifier != 0)
        {
            fireRate *= difficultyModifier;
            damage *= (int)difficultyModifier;
        }
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {

    }

    public virtual void Hit(int hitDamage)
    {
        flashAnimation.Play("flash");
    }

    public virtual void HitWithKnockback(int hit, Node2D collidee)
    {
        GD.Print("Got hit by something!");
        Hit(hit);
        KnockBack(collidee);
    }

    public async void KnockBack(Node2D collidee)
    {
        if (knockBacked)
            return;
        knockBacked = true;
        knockBackSource = collidee;
        Vector2 directionAway = -1 * GlobalPosition.DirectionTo(knockBackSource.GlobalPosition);
        knockBack = directionAway * 1;
        canMove = false;
        GD.Print(knockBack);
        await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
        knockBacked = false;
        canMove = true;
    }


    public virtual void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        GameManager.Instance.EnemyDied(Position);
        dieSfx.Play();
        QueueFree();
    }
}

using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export]
    public int speed { get; set; } = 400;

    [Export]
    public int bulletSpeed { get; set; } = 750;

    [Export]
    public int bulletDamage { get; set; } = 1;

    public int extraBulletDamage = 0;

    [Export]
    public int maxHP = 3;

    private int curHP = 0;

    [Export]
    public PackedScene bullet = GD.Load<PackedScene>("res://Scenes/bullet.tscn");

    [Export]
    public CollisionShape2D collider;

    [Export]
    public Label healthUI;

    [Export]
    public Sprite2D sprite;

    [Export]
    public AnimationPlayer flashAnimation;

    public bool canControl { get; set; } = false;

    public bool canMove { get; set; } = false;

    public Vector2 screenSize;

    private Vector2 knockBack = Vector2.Zero;
    private bool canBeHit = true;

    private bool knockBacked = false;

    private CharacterBody2D knockBackSource;

    [Export]
    public PackedScene dagger = GD.Load<PackedScene>("res://Player/dagger.tscn");

    [Export]
    public Marker2D daggerHolder;

    private Dagger daggerRef;

    public bool hasSuperPower;

    [Export]
    public PackedScene shield = GD.Load<PackedScene>("res://Player/shield.tscn");

    [Export]
    public Marker2D shieldHolder;

    private Shield shieldRef;

    [Export]
    private AudioStreamPlayer2D bulletSfx;

    [Export]
    private AudioStreamPlayer2D hurtSfx;

    [Export]
    private AudioStreamPlayer2D dieSfx;

    public override void _Ready()
    {
        screenSize = GetViewportRect().Size;
        curHP = maxHP;
        canControl = true;
        canMove = true;
        healthUI.Text = "" + curHP;
    }

    public override void _Process(double delta)
    {
        GetInput(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        var collision = MoveAndCollide(Velocity * (float)delta);
        if (collision != null)
        {
            try
            {
                if (((CharacterBody2D)collision.GetCollider()).IsInGroup("Enemies"))
                {
                    HitWithKnockback(2, (CharacterBody2D)collision.GetCollider());
                }
            }
            catch
            {
                Velocity = Vector2.Zero;
            }

        }
        Position += knockBack * speed * (float)delta;
        knockBack = knockBack.Lerp(Vector2.Zero, 0.1f);

    }


    public void GetInput(double delta)
    {

        if (!canControl)
            return;

        Vector2 velocity = Vector2.Zero; // The player's movement vector.
        if (canMove)
        {
            if (Input.IsActionPressed("move_right"))
            {
                velocity.X += 1;
            }

            if (Input.IsActionPressed("move_left"))
            {
                velocity.X -= 1;
            }

            if (Input.IsActionPressed("move_down"))
            {
                velocity.Y += 1;
            }

            if (Input.IsActionPressed("move_up"))
            {
                velocity.Y -= 1;
            }

            if (Input.IsActionJustPressed("shoot"))
            {
                Shoot();
            }

            if (velocity.Length() > 0)
            {
                velocity = velocity.Normalized() * speed;
            }
        }

        Position += velocity * (float)delta;
        Position = new Vector2(
            x: Mathf.Clamp(Position.X, 10, screenSize.X - 10),
            y: Mathf.Clamp(Position.Y, 15, screenSize.Y - 15)
        );

        LookAt(GetGlobalMousePosition());
    }


    private void Shoot()
    {
        var b = (Bullet)bullet.Instantiate();
        b.Start(GetNode<Node2D>("BulletSpawn").GlobalPosition, Rotation, bulletDamage + extraBulletDamage, bulletSpeed, false);
        GetTree().Root.AddChild(b);
        bulletSfx.Play();
        if (hasSuperPower)
        {
            if (daggerRef != null)
            {
                daggerRef.Shoot(Rotation, bulletDamage + extraBulletDamage, bulletSpeed);
            }
        }
    }

    public void Die()
    {
        if (hasSuperPower) //if you have super power up instead of taking lethal damage you lose the power instead
        {
            DestroyDagger();
            DestroyShield();
            hasSuperPower = false;
            Heal(1);
            return;
        }
        canControl = false;
        GD.Print("Dedge");
        GetNode<Node2D>("Sprite").Visible = false;
        collider.Disabled = true;
        dieSfx.Play();
        GameManager.Instance.PlayerDeath();
    }



    public void Hit(int hitDamage)
    {
        //Flash damage and become immune for a sec
        if (canBeHit)
        {
            canBeHit = false;
            GD.Print("Hit for " + hitDamage);
            HitReact(hitDamage);
        }

    }

    public void HitWithKnockback(int hit, CharacterBody2D collidee)
    {
        Hit(hit);
        KnockBack(collidee);
    }

    private async void HitReact(int hitDamage)
    {
        ChangeHP(-1 * hitDamage);
        if (curHP == 0)
            Die();
        flashAnimation.Play("Flash");
        hurtSfx.Play();
        await ToSignal(GetTree().CreateTimer(0.4f), SceneTreeTimer.SignalName.Timeout);
        canBeHit = true;

    }
    public async void KnockBack(CharacterBody2D collidee)
    {

        if (knockBacked)
            return;
        knockBacked = true;
        knockBackSource = collidee;
        Vector2 directionAway = -1 * GlobalPosition.DirectionTo(knockBackSource.GlobalPosition);
        knockBack = directionAway * 2;
        canMove = false;
        GD.Print(knockBack);
        await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
        knockBacked = false;
        canMove = true;
    }

    private void ChangeHP(int changeAmount)
    {
        curHP += changeAmount;
        if (curHP < 0)
            curHP = 0;
        else if (curHP > maxHP)
            curHP = maxHP;
        healthUI.Text = "" + curHP;
    }

    public void Heal(int healAmount)
    {
        ChangeHP(healAmount);
    }

    public void UpgradeHealth(int upgradeAmount)
    {
        maxHP += upgradeAmount;
        ChangeHP(maxHP - curHP);
    }

    public async void BuffDamage(int buffAmount, float buffTime)
    {
        extraBulletDamage = buffAmount;
        await ToSignal(GetTree().CreateTimer(buffTime), SceneTreeTimer.SignalName.Timeout);
        extraBulletDamage = 0;
    }


    public void CreateDagger()
    {
        var d = (Dagger)dagger.Instantiate();
        daggerHolder.AddChild(d);
        hasSuperPower = true;
        daggerRef = d;
    }

    private void DestroyDagger()
    {
        if (daggerRef != null)
        {
            daggerRef.Destroy();
            hasSuperPower = false;
        }
    }

    public void CreateShield()
    {
        if (shieldRef == null)
        {
            var s = (Shield)shield.Instantiate();
            shieldHolder.AddChild(s);
            hasSuperPower = true;
            shieldRef = s;
        }
    }

    private void DestroyShield()
    {
        if (shieldRef != null)
        {
            shieldRef.Destroy();
            hasSuperPower = false;
        }
    }
}

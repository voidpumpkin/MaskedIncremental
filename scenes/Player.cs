using Godot;
using System;
using System.Linq;

public partial class Player : CharacterBody2D
{
    private float BaseSpeed = 30f;
    private float Speed;
    private PackedScene _macheteSword;
    private float _swordOffset = 16f;
    private bool _isAttacking = false;
    private Node2D _hand;
    private Sprite2D _sprite;
    private AnimationPlayer _animation;
    private bool _isWalking = false;

    public override void _Ready()
    {
        _macheteSword = GD.Load<PackedScene>("res://scenes/machete.tscn");
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _hand = GetNode<Node2D>("Hand");
        _animation = GetNode<AnimationPlayer>("AnimationPlayer");
        _animation.AnimationFinished += OnAnimationFinished;
        OnUpgradesUpdated();
        GetNode<GlobalState>("/root/GlobalState").UpgradesUpdated += OnUpgradesUpdated;
    }

    private void OnUpgradesUpdated()
    {
        var speedUpgrades = GetNode<GlobalState>("/root/GlobalState").GetUpgrades<SpeedUpgrade>();
        Speed = BaseSpeed + speedUpgrades.Sum(up => up.ExtraSpeed);
        GetNode<Node2D>("PickupArea").Scale =
            Vector2.One * (((Mathf.Sqrt(Speed / BaseSpeed) - 1f) * 0.3f) + 1f);
        _animation.SpeedScale = Mathf.Sqrt(Speed / BaseSpeed);
    }

    public override void _ExitTree()
    {
        GetNode<GlobalState>("/root/GlobalState").UpgradesUpdated -= OnUpgradesUpdated;
    }

    public override void _Process(double delta)
    {
        ProcessMovement(delta); // TODO add delta
        ProcessAttack();
    }

    private void ProcessAttack()
    {
        if (_isAttacking)
        {
            return;
        }

        var attackDirection = Input.GetVector(
            "attack_left",
            "attack_right",
            "attack_up",
            "attack_down"
        );
        if (attackDirection == Vector2.Zero)
        {
            return;
        }

        SpawnSword(attackDirection.Normalized());
    }

    private void SpawnSword(Vector2 direction)
    {
        _isAttacking = true;

        var sword = _macheteSword.Instantiate<Machete>();
        _hand.AddChild(sword);

        sword.GlobalPosition = _hand.GlobalPosition + direction * _swordOffset;
        sword.Setup(direction);

        GetTree().CreateTimer(0.2).Timeout += () => _isAttacking = false;
    }

    private void ProcessMovement(double delta)
    {
        var velocity = Velocity;
        var direction = Input.GetVector("left", "right", "up", "down");

        var walkingNow = direction != Vector2.Zero;

        if (walkingNow)
        {
            velocity.Y = direction.Y * Speed;
            velocity.X = direction.X * Speed;

            if (!_isWalking)
            {
                _isWalking = true;
                _animation.Play("walk"); // play once
            }
        }
        else
        {
            velocity.Y = Mathf.MoveToward(Velocity.Y, 0, Speed);
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
            _isWalking = false;
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == "walk" && _isWalking)
        {
            _animation.Play("walk");
        }
    }
}

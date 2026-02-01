using Godot;
using System;

[GlobalClass]
public partial class Citizen : CharacterBody2D
{
    private float Speed = 10f;
    private Vector2 Goal;

    private bool screamed = false;

    public HealthComponent HealthComponent { get; private set; }
    private AnimationPlayer _animation;
    private bool _isWalking = false;
    private bool _isRunningAway = false;

    public override void _Ready()
    {
        var camera = GetParent().Unwrap<Node>().FindFirstType<Camera2D>();
        var visibleRect = camera.GetCanvasTransform().AffineInverse() * camera.GetViewportRect();
        RandomNumberGenerator rng = new RandomNumberGenerator();
        rng.Randomize();

        Goal = new Vector2(
            rng.RandfRange(visibleRect.Position.X, visibleRect.End.X),
            rng.RandfRange(visibleRect.Position.Y, visibleRect.End.Y)
        );

        HealthComponent = GetNode<HealthComponent>("HealthComponent");
        _animation = GetNode<AnimationPlayer>("AnimationPlayer");
        _animation.AnimationFinished += OnAnimationFinished;
        HealthComponent.HealthUpdated += OnHealthUpdated;

        GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").PitchScale = rng.RandfRange(0.6f, 1.6f);
        GetNode<AudioStreamPlayer2D>("DeathAudio").PitchScale += GetNode<AudioStreamPlayer2D>(
            "AudioStreamPlayer2D"
        ).PitchScale;
        HealthComponent.HealthUpdated += () =>
        {
            var sound = GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D");
            if (!sound.Playing && !screamed)
            {
                screamed = true;
                sound.Play();
            }
        };
        HealthComponent.Died += () =>
        {
            var sound = GetNode<AudioStreamPlayer2D>("DeathAudio");
            sound.Play();
            Visible = false;
            sound.Finished += () =>
            {
                QueueFree();
            };
        };
    }

    public override void _Process(double delta)
    {
        if (Position.DistanceTo(Goal) > 5f)
        {
            Vector2 direction = (Goal - Position).Normalized();
            Velocity = direction * Speed;

            if (!_isWalking)
            {
                _animation.Play("walk"); // play once
            }
        }
        else
        {
            Velocity = Vector2.Zero;
            _isWalking = false;
        }
        MoveAndSlide();
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == "walk" && _isWalking)
        {
            _animation.Play("walk");
        }
    }

    private void OnHealthUpdated()
    {
        StartRunAway(HealthComponent.LastHitDirection ?? Vector2.Zero);
    }
    
    private void StartRunAway(Vector2 direction)
    {
        if (_isRunningAway)
        {
            return;
        }

        _isWalking = true;
        _isRunningAway = true;
        Goal = Position + direction * 100f;
    }
}

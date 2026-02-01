using Godot;
using System.Linq;

public partial class Machete : Node2D
{
    private float _lifeTime = 0.15f;
    private string _swingAnimation = "swing";
    private float _spriteFacingOffset = -Mathf.Pi / 4f;
    private AnimationPlayer _animation;

    public override void _Ready()
    {
        _animation = GetNode<AnimationPlayer>("AnimationPlayer");
        _animation.Play(_swingAnimation);
        _animation.AnimationFinished += OnAnimationFinished;

        Scale *= (
            1
            + GetNode<GlobalState>("/root/GlobalState")
                .GetUpgrades<AreaUpgrade>()
                .Sum(up => up.PercentageIncrease / 100f)
        );
    }

    public void Setup(Vector2 direction)
    {
        var realDirection = -direction;
        Rotation = realDirection.Angle();

        var s = Scale;
        s.Y = direction.X > 0 ? -Mathf.Abs(s.Y) : Mathf.Abs(s.Y);
        Scale = s;
    }

    public override void _Process(double delta) { }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == _swingAnimation)
        {
            QueueFree();
        }
    }
}

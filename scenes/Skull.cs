using Godot;

public partial class Skull : Node2D
{
    [Signal]
    public delegate void CollectablePickedEventHandler();

    private bool _collected;

    public override void _Ready()
    {
        var area = GetNode<Area2D>("Area2D");
        area.AreaEntered += OnAreaEntered;
    }

    private void OnAreaEntered(Node body)
    {
        if (_collected)
        {
            return;
        }

        _collected = true;

        EmitSignalCollectablePicked();
        QueueFree();
    }
}

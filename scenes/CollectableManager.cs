using Godot;
using System;
using System.Linq;

public partial class CollectableManager : Node
{
    private PackedScene _skullScene;
    private GlobalState _globalState;

    public override void _Ready()
    {
        var citizenManager = GetOwner().Unwrap<Node>().FindFirstType<CitizenManager>();
        _skullScene = GD.Load<PackedScene>("res://scenes/skull.tscn");
        _globalState = GetNode<GlobalState>("/root/GlobalState");
        citizenManager.CitizenDied += HandleCitizenDied;
    }

    private void HandleCitizenDied(Citizen citizen)
    {
        CallDeferred(nameof(SpawnCollectable), citizen.GlobalPosition);
    }

    private void SpawnCollectable(Vector2 position)
    {
        var skullCount =
            1
            * (
                1
                + GetNode<GlobalState>("/root/GlobalState")
                    .GetUpgrades<SkullMultiplierUpgrade>()
                    .Sum(up => up.SkullMultiplier)
            );

        for (var i = 0; i < skullCount; i++)
        {
            var skull = _skullScene.Instantiate().Unwrap<Skull>();
            skull.GlobalPosition = position;
            skull.CollectablePicked += HandleSkullPicked;
            GetOwner().AddChild(skull);
        }
    }

    private void HandleSkullPicked()
    {
        _globalState.AddSkullCurrencyCount(1);
    }
}

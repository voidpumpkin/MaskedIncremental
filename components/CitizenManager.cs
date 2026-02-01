using Godot;
using Godot.Collections;
using System;
using System.Linq;

[GlobalClass]
public partial class CitizenManager : Node
{
    [Export]
    public uint BasePopulation = 5;

    private uint population;

    private PackedScene CitizenScene;
    private uint SpawnPadding = 30;

    [Signal]
    public delegate void CitizenDiedEventHandler(Citizen citizen);

    public override void _Ready()
    {
        CitizenScene = GD.Load<PackedScene>("res://scenes/citizen.tscn");
        UpdatePopulation();
        GetNode<GlobalState>("/root/GlobalState").UpgradesUpdated += UpdatePopulation;
    }

    public override void _Process(double delta)
    {
        var citizens = GetOwner().Unwrap<Node>().FindManyType<Citizen>();
        if (citizens.Count < population)
        {
            SpawnCitizen();
        }
    }

    public override void _ExitTree()
    {
        GetNode<GlobalState>("/root/GlobalState").UpgradesUpdated -= UpdatePopulation;
    }

    private void UpdatePopulation()
    {
        population =
            BasePopulation
            * (
                1
                + (uint)
                    GetNode<GlobalState>("/root/GlobalState")
                        .GetUpgrades<PopulationUpgrade>()
                        .Sum(up => up.PopulationMultiplier)
            );
    }

    private void SpawnCitizen()
    {
        var camera = GetOwner().Unwrap<Node>().FindFirstType<Camera2D>();
        var visibleRect = camera.GetCanvasTransform().AffineInverse() * camera.GetViewportRect();
        var rng = new RandomNumberGenerator();
        rng.Randomize();

        var citizen = CitizenScene.Instantiate().Unwrap<Citizen>();
        citizen.GlobalPosition = new Vector2(
            rng.RandfRange(visibleRect.Position.X + SpawnPadding, visibleRect.End.X - SpawnPadding),
            rng.RandfRange(visibleRect.Position.Y + SpawnPadding, visibleRect.End.Y - SpawnPadding)
        );
        GetOwner().AddChild(citizen);
        citizen.HealthComponent.Died += () =>
        {
            EmitSignalCitizenDied(citizen);
        };
    }
}

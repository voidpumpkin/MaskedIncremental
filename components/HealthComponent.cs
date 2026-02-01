using Godot;
using System;

[GlobalClass]
public partial class HealthComponent : Area2D
{
    [Export]
    public float MaxHealth = 100f;

    [Export]
    public float CurrentHealth { get; private set; }

    [Signal]
    public delegate void DiedEventHandler();

    [Signal]
    public delegate void HealthUpdatedEventHandler();
    
    public Vector2? LastHitDirection { get; private set; }

    public void Damage(float amount, Vector2 hitDirection)
    {
        CurrentHealth -= amount;
        LastHitDirection = hitDirection;
        EmitSignalHealthUpdated();

        if (CurrentHealth <= 0)
        {
            QueueFree();
            EmitSignalDied();
        }
    }

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
    }
}

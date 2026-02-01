using Godot;
using System;
using System.Linq;

[GlobalClass]
public partial class DamageArea : Area2D
{
    [Export]
    public float Damage = 10;

    public override void _Ready()
    {
        AreaEntered += otherArea =>
        {
            if (otherArea is HealthComponent healthComponent)
            {
                var hitDirection = (otherArea.GlobalPosition - GlobalPosition).Normalized();
                
                var extraDamage = GetNode<GlobalState>("/root/GlobalState")
                    .GetUpgrades<DamageUpgrade>()
                    .Sum(up => up.ExtraDamage);
                healthComponent.Damage(Damage + extraDamage, hitDirection);
            }
        };
    }
}

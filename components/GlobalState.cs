using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class GlobalState : Node
{
    public uint SkullCurrencyCount { get; private set; } = 0;

    [Signal]
    public delegate void SkullCurrencyCountUpdatedEventHandler();

    public void AddSkullCurrencyCount(uint skullCurrencyCount)
    {
        SkullCurrencyCount += skullCurrencyCount;
        EmitSignalSkullCurrencyCountUpdated();
    }

    public List<IUpgrade> Upgrades { get; private set; } = new();

    [Signal]
    public delegate void UpgradesUpdatedEventHandler();

    public List<T> GetUpgrades<T>()
        where T : IUpgrade
    {
        return Upgrades.Where(up => up is T).Select(up => (T)up).ToList();
    }

    public bool BuyUpgrade(UpgradeType upgradeType)
    {
        var cost = GetNextCost(upgradeType);
        if (cost is null)
        {
            return false;
        }
        if (SkullCurrencyCount < cost)
        {
            return false;
        }
        SkullCurrencyCount -= (uint)cost;
        Upgrades.Add(upgradeType.New());
        EmitSignalSkullCurrencyCountUpdated();
        EmitSignalUpgradesUpdated();
        return true;
    }

    public uint GetUpgradeCount(UpgradeType upgradeType)
    {
        var upgrades = Upgrades.Where(upgrade => upgrade.Type == upgradeType);
        return (uint)upgrades.Count();
    }

    public uint? GetNextCost(UpgradeType upgradeType)
    {
        var upgradesCount = GetUpgradeCount(upgradeType);
        if (upgradesCount >= upgradeType.GetLimit())
        {
            return null;
        }

        if (upgradesCount == 0)
        {
            return upgradeType.FirstCost();
        }

        return upgradesCount * upgradeType.Scale();
    }
}

public enum UpgradeType
{
    Damage,
    Area,
    Speed,
    Population,
    SkullMultiplier
}

public static class UpgradeTypeExtensions
{
    public static uint GetLimit(this UpgradeType upgradeType)
    {
        return upgradeType switch
        {
            UpgradeType.Damage => 10,
            UpgradeType.Area => 10,
            UpgradeType.Speed => 10,
            UpgradeType.Population => 10,
            UpgradeType.SkullMultiplier => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(upgradeType), upgradeType, null)
        };
    }

    public static uint FirstCost(this UpgradeType upgradeType)
    {
        return upgradeType switch
        {
            UpgradeType.Damage
            or UpgradeType.Area
            or UpgradeType.Speed
            or UpgradeType.Population
                => 1,
            UpgradeType.SkullMultiplier => 20,
            _ => throw new ArgumentOutOfRangeException(nameof(upgradeType), upgradeType, null)
        };
    }

    public static uint Scale(this UpgradeType upgradeType)
    {
        return upgradeType switch
        {
            UpgradeType.Damage
            or UpgradeType.Area
            or UpgradeType.Speed
            or UpgradeType.Population
                => 5,
            UpgradeType.SkullMultiplier => 80,
            _ => throw new ArgumentOutOfRangeException(nameof(upgradeType), upgradeType, null)
        };
    }

    public static IUpgrade New(this UpgradeType upgradeType)
    {
        return upgradeType switch
        {
            UpgradeType.Damage => new DamageUpgrade(10),
            UpgradeType.Area => new AreaUpgrade(20),
            UpgradeType.Speed => new SpeedUpgrade(50f),
            UpgradeType.Population => new PopulationUpgrade(1),
            UpgradeType.SkullMultiplier => new SkullMultiplierUpgrade(1),
            _ => throw new ArgumentOutOfRangeException(nameof(upgradeType), upgradeType, null)
        };
    }
}

public interface IUpgrade
{
    public UpgradeType Type { get; }
}

public class DamageUpgrade(float extraDamage) : IUpgrade
{
    public UpgradeType Type => UpgradeType.Damage;

    public float ExtraDamage = extraDamage;
}

public class AreaUpgrade(uint percentageIncrease) : IUpgrade
{
    public UpgradeType Type => UpgradeType.Area;

    public uint PercentageIncrease = percentageIncrease;
}

public class SpeedUpgrade(float extraSpeed) : IUpgrade
{
    public UpgradeType Type => UpgradeType.Speed;

    public float ExtraSpeed = extraSpeed;
}

public class PopulationUpgrade(uint populationMultiplier) : IUpgrade
{
    public UpgradeType Type => UpgradeType.Population;

    public uint PopulationMultiplier = populationMultiplier;
}

public class SkullMultiplierUpgrade(uint SkullMultiplier) : IUpgrade
{
    public UpgradeType Type => UpgradeType.SkullMultiplier;

    public uint SkullMultiplier = SkullMultiplier;
}

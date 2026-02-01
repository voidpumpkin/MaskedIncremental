using Godot;
using System;

[Tool]
public partial class UpgradeCardUI : PanelContainer
{
    private UpgradeType upgradeType = UpgradeType.Damage;

    [Export]
    public UpgradeType UpgradeType
    {
        get => upgradeType;
        set
        {
            upgradeType = value;
            if (Engine.IsEditorHint())
            {
                HandleUpgradeTypeUpdate();
            }
        }
    }

    public override void _Ready()
    {
        HandleUpgradeTypeUpdate();
        if (!Engine.IsEditorHint())
        {
            var globalState = GetNode<GlobalState>("/root/GlobalState");
            FindChild("BuyButton").Unwrap<Button>().Pressed += () =>
            {
                globalState.BuyUpgrade(upgradeType);
            };
            globalState.UpgradesUpdated += HandleUpgradeTypeUpdate;
        }
    }

    public void HandleUpgradeTypeUpdate()
    {
        FindChild("NameLabel").Unwrap<Label>().Text = upgradeType.ToString();
        FindChild("MaxLabel").Unwrap<Label>().Text = upgradeType.GetLimit().ToString();
        if (!Engine.IsEditorHint())
        {
            var globalState = GetNode<GlobalState>("/root/GlobalState");
            FindChild("CountLabel").Unwrap<Label>().Text = globalState
                .GetUpgradeCount(upgradeType)
                .ToString();
            FindChild("SkullsUI").Unwrap<SkullsUI>().SkullCount =
                globalState.GetNextCost(upgradeType) ?? 9999;
            if (globalState.GetUpgradeCount(upgradeType) >= upgradeType.GetLimit())
            {
                FindChild("BuyButton").Unwrap<Button>().Text = "Maxed";
                FindChild("BuyButton").Unwrap<Button>().Disabled = true;
            }
        }
    }

    public override void _ExitTree()
    {
        if (!Engine.IsEditorHint())
        {
            GetNode<GlobalState>("/root/GlobalState").UpgradesUpdated -= HandleUpgradeTypeUpdate;
        }
    }
}

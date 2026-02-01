using Godot;
using System;

public partial class CurrentSkullsUI : BoxContainer
{
    public override void _Ready()
    {
        var globalState = GetNode<GlobalState>("/root/GlobalState");
        UpdateSkulls();
        globalState.SkullCurrencyCountUpdated += UpdateSkulls;
    }

    public void UpdateSkulls()
    {
        var globalState = GetNode<GlobalState>("/root/GlobalState");
        GetNode<SkullsUI>("SkullsUI").SkullCount = globalState.SkullCurrencyCount;
    }

    public override void _ExitTree()
    {
        GetNode<GlobalState>("/root/GlobalState").SkullCurrencyCountUpdated -= UpdateSkulls;
    }
}

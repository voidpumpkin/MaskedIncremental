using Godot;
using System;

[Tool]
public partial class SkullsUI : MarginContainer
{
    private uint _skullCount = 0;

    [Export]
    public uint SkullCount
    {
        get => _skullCount;
        set
        {
            var label = FindChild("Label");
            if (label != null)
            {
                label.Unwrap<Label>().Text = value.ToString();
            }
            _skullCount = value;
        }
    }
}

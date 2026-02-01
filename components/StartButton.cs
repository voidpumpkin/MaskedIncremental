using Godot;
using System;

[GlobalClass]
public partial class StartButton : Button
{
    public override void _Ready()
    {
        ButtonDown += () =>
        {
            GetTree().ChangeSceneToFile("res://scenes/main.tscn");
        };
    }
    
    
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("continue"))
        {
            EmitSignalButtonDown();
        }
    }
}

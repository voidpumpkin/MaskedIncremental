using Godot;
using System;

public partial class SplashScreen : Node2D
{
    public override void _Ready()
    {
        GetNode<Timer>("Timer").Timeout += () =>
        {
            GetTree().ChangeSceneToFile("res://scenes/main.tscn");
        };
    }
}

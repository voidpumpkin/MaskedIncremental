using Godot;

public partial class TimeProgressBar : Control
{
    private ProgressBar _progressBar;
    private float _timeElapsed;

    public override void _Ready()
    {
        GetNode<Timer>("Timer").Timeout += () =>
        {
            GetTree().ChangeSceneToFile("res://scenes/hub.tscn");
        };

        _progressBar = GetNode<ProgressBar>("ProgressBar");

        _progressBar.MinValue = 0;
        _progressBar.MaxValue = 100;
        _progressBar.Value = 0;
        _timeElapsed = 0f;
    }

    public override void _Process(double delta)
    {
        var timer = GetNode<Timer>("Timer");
        if (timer.TimeLeft <= 0)
        {
            return;
        }

        var elapsedTime = timer.WaitTime - timer.TimeLeft;

        var percent = (elapsedTime / timer.WaitTime) * 100f;
        _progressBar.Value = percent;
    }
}

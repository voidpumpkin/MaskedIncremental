using Godot;
using System;

public partial class MusicPlayer : AudioStreamPlayer2D
{
    private Tween _tween;

    private const float _normalVolumeDb = -2f;
    private const float _quietVolumeDb = -15f;

    public override void _Ready()
    {
        Finished += OnMusicFinished;

        if (!Playing)
        {
            Play();
        }
    }

    private void OnMusicFinished()
    {
        Play();
    }

    public void SetNormalVolume()
    {
        FadeToDb(_normalVolumeDb, 0.5f);
    }

    public void SetQuietVolume()
    {
        FadeToDb(_quietVolumeDb, 0.5f);
    }

    private void FadeToDb(float targetDb, float seconds)
    {
        // Stop previous fade if one is running
        if (_tween != null && _tween.IsRunning())
            _tween.Kill();

        _tween = CreateTween();
        _tween
            .TweenProperty(this, "volume_db", targetDb, seconds)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
    }
}

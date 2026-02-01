using Godot;

public partial class Hub : Control
{
	public override void _Ready()
	{
		var music = GetNode<MusicPlayer>("/root/MusicPlayer");
		music.SetQuietVolume();
	}
}

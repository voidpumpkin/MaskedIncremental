using Godot;
using System;

public partial class SkullCounterUI : Control
{
	private Label _label;
	private GlobalState _globalState;

	public override void _Ready()
	{
		_label = GetNode<Label>("Label");
		_globalState = GetNode<GlobalState>("/root/GlobalState");
		UpdateLabel();
		_globalState.SkullCurrencyCountUpdated += UpdateLabel;
	}

	public override void _ExitTree()
	{
		_globalState.SkullCurrencyCountUpdated -= UpdateLabel;
	}
	
	private void UpdateLabel()
	{
		if (_label != null)
		{
			_label.Text = _globalState.SkullCurrencyCount.ToString();
		}
	}
}

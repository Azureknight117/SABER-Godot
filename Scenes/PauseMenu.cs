using Godot;
using System;

public partial class PauseMenu : VBoxContainer
{
	[Export]
	private PackedScene menuScene;
	public override void _Ready()
	{
	}



	public void OnResumeButtonPressed()
	{
		GetTree().Paused = false;
		Hide();
	}


}

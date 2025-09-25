using Godot;
using System;

public partial class MusicPlayer : AudioStreamPlayer2D
{
	// Called when the node enters the scene tree for the first time.
	public void OnFinish()
	{
		Play();
	}
}

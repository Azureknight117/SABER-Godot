using Godot;
using System;

public partial class ScreenBorder : Area2D
{

	public void OnBodyEntered()
	{
		GD.Print("Entered area");
	}
}

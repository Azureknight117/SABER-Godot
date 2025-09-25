using Godot;
using Godot.Collections;
using System;

public partial class StartScreen : Node2D
{

    [Export]
    Array<VBoxContainer> menus = new Array<VBoxContainer>();

    int currentMenu = 0;

    [Export]
    AudioStreamPlayer2D buttonSfx;

    public void OnStartPressed()
    {
        buttonSfx.Play();
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("res://Scenes/main.tscn");
    }

    public void OnControlsPressed()
    {
        buttonSfx.Play();
        DisableMenu(currentMenu);
        currentMenu = 1;
        EnableMenu(currentMenu);

    }

    public void OnCreditsPressed()
    {
        buttonSfx.Play();
        DisableMenu(currentMenu);
        currentMenu = 2;
        EnableMenu(currentMenu);
    }

    public void OnBackButtonPressed()
    {
        buttonSfx.Play();
        DisableMenu(currentMenu);
        currentMenu = 0;
        EnableMenu(currentMenu);
    }

    public void OnQuitPressed()
    {
        GetTree().Quit();
    }

    private void DisableMenu(int index)
    {
        menus[index].Visible = false;
    }

    private void EnableMenu(int index)
    {
        menus[index].Visible = true;
    }
}

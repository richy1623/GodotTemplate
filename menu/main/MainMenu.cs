using System;
using System.Threading.Tasks;
using Godot;

public partial class MainMenu : Control
{
    // Navigation code passes this scene to the transition/overlay managers rather
    // than loading the same resource at each button callback.
    public static readonly PackedScene MainMenuScene = GD.Load<PackedScene>(
        "res://menu/main/MainMenu.tscn"
    );

    public override void _Ready()
    {
        AudioPlayer.Instance.PlayTitleMusic();
    }

    private static void OnPlayButtonPressed()
    {
        // Start the music transition immediately; scene loading is handled by the
        // shared visual transition manager.
        AudioPlayer.Instance.PlayGameMusic();
        SceneTransitionManager.Instance.TransitionScene(Game.GameScene);
    }

    private static void OnSettingsButtonPressed()
    {
        MenuManager.Instance.OpenSettingsMenu();
    }

    private static void OnResetProgressButtonPressed()
    {
        SaveManager.Instance.ResetSaveData();
    }

    private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}

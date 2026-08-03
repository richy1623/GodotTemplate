using System;
using Godot;

public partial class GameMenu : Control
{
    // This scene is instantiated by UiOverlayManager as a paused overlay.
    public static readonly PackedScene GameMenuScene = GD.Load<PackedScene>(
        "res://game/GameMenu.tscn"
    );

    private void OnReturnPressed()
    {
        // Freeing the overlay lets UiOverlayManager restore the previous overlay
        // or unpause the game through its TreeExited handler.
        QueueFree();
    }

    private void OnSettingsPressed()
    {
        MenuManager.Instance.OpenSettingsMenu();
    }

    private void OnMainMenuPressed()
    {
        SceneTransitionManager.Instance.TransitionScene(MainMenu.MainMenuScene);
    }
}

using System;
using System.Collections.Generic;
using Godot;

public partial class MenuManager : Node
{
    // Autoload coordinator for menu actions that affect overlays, audio, or scenes.
    public static MenuManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    /// <summary>Opens the pause overlay over the current scene.</summary>
    public void OpenPauseMenu()
    {
        UiOverlayManager.Instance.Open(GameMenu.GameMenuScene);
    }

    /// <summary>Opens the settings overlay.</summary>
    public void OpenSettingsMenu()
    {
        UiOverlayManager.Instance.Open(SettingsMenu.SettingsMenuScene);
    }

    /// <summary>Starts gameplay and switches to the tutorial scene.</summary>
    public void OpenTutorialMenu()
    {
        AudioPlayer.Instance.PlayGameMusic();
        SceneTransitionManager.Instance.TransitionScene(Game.GameScene);
    }
}

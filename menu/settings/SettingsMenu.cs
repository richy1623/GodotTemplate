using System;
using System.Diagnostics;
using Godot;

public partial class SettingsMenu : Control
{
    // These paths are part of SettingsMenu.tscn's node contract; renaming those
    // nodes requires updating this class as well.
    public static readonly PackedScene SettingsMenuScene = GD.Load<PackedScene>(
        "res://menu/settings/SettingsMenu.tscn"
    );
    private HSlider _soundSlider;
    private HSlider _musicSlider;
    private CheckBox _fullscreen;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        // Get Settings Options
        _soundSlider = GetNode<HSlider>("Panel/MarginContainer/SettingsOptions/SoundSlider");
        _musicSlider = GetNode<HSlider>("Panel/MarginContainer/SettingsOptions/MusicSlider");
        _fullscreen = GetNode<CheckBox>("Panel/MarginContainer/SettingsOptions/FullscreenCheckBox");

        // Set Settings Options
        _soundSlider.Value = SettingsManager.Instance.GetSoundEffectVolume();
        _musicSlider.Value = SettingsManager.Instance.GetMusicVolume();
        _fullscreen.ButtonPressed = SettingsManager.Instance.GetFullScreenOn();

        SetSettingsValues();
    }

    /// <summary>Refreshes the controls from the persisted settings.</summary>
    public void SetSettingsValues()
    {
        _soundSlider.Value = SettingsManager.Instance.GetSoundEffectVolume();
        _musicSlider.Value = SettingsManager.Instance.GetMusicVolume();
        _fullscreen.ButtonPressed = SettingsManager.Instance.GetFullScreenOn();
    }

    /// <summary>Saves a changed effects slider value.</summary>
    public void OnSoundEffectsChange(double value)
    {
        float volume = (float)value;
        if (SettingsManager.Instance.GetSoundEffectVolume() == volume)
        {
            return;
        }

        SettingsManager.Instance.UpdateSfxVolume(volume);
    }

    /// <summary>Saves a changed music slider value.</summary>
    public void OnMusicChange(double value)
    {
        float volume = (float)value;
        if (SettingsManager.Instance.GetMusicVolume() == volume)
            return;

        SettingsManager.Instance.UpdateMusicVolume(volume);
    }

    /// <summary>Saves and applies the fullscreen toggle.</summary>
    public void OnFullscreenToggled(bool isTOggledOn)
    {
        SettingsManager.Instance.UpdateFullScreenOn(isTOggledOn);
    }

    private void OnBackButtonPressed()
    {
        QueueFree();
    }
}

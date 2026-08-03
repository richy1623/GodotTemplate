using System;
using System.Text.Json;
using Godot;

public partial class Settings : Resource
{
    // This Resource is serialized to user://Settings.tres by SettingsManager.
    // Volume values are percentages in the 0-100 range.
    [Export]
    public float SoundEffectsVolume = 80;

    [Export]
    public float MusicVolume = 20;

    [Export]
    public bool FullScreenOn = false;

    [Export]
    public bool HasSeenIntro = false;

    /// <summary>Returns the persisted values for diagnostic logging.</summary>
    public override string ToString()
    {
        return $"Settings: {{SoundEffectsVolume: {SoundEffectsVolume}, MusicVolume: {MusicVolume}, FullScreenOn: {FullScreenOn}, HasSeenIntro: {HasSeenIntro}}}";
    }
}

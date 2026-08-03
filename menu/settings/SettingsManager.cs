using System;
using Godot;

public partial class SettingsManager : Node
{
    // Autoload singleton for persisted settings and their immediate runtime effects.
    public static SettingsManager Instance { get; private set; }
    private Settings _settings;
    private readonly string FileName = "user://Settings.tres";

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        LoadSettings();
        Instance = this;
    }

    /// <summary>Writes the current settings resource to user storage.</summary>
    public void SaveSettingsToFile()
    {
        Error result = ResourceSaver.Save(_settings, FileName);
        if (result != Error.Ok)
        {
            GD.PushError($"Could not save settings to {FileName}: {result}");
        }
    }

    /// <summary>Loads saved settings, applies defaults, and sets display mode.</summary>
    public void LoadSettings()
    {
        if (ResourceLoader.Exists(FileName))
        {
            _settings = ResourceLoader.Load<Settings>(FileName);

            if (_settings == null)
            {
                GD.PushWarning($"Could not load settings from {FileName}; using defaults.");
                _settings = new();
            }
        }
        else
        {
            _settings = new();
        }
        SetScreenWindowMode();

        // Music and SFX are applied when AudioPlayer starts, after this manager has
        // loaded the resource and can provide the saved values.
    }

    /// <summary>
    /// Updates the music volume with the specified value.
    /// </summary>
    /// <param name="musicVolume">The new music volume level, clamped between 0 and 100.</param>
    public void UpdateMusicVolume(float musicVolume)
    {
        // Clamp the music volume between 0 and 100
        musicVolume = Math.Clamp(musicVolume, 0, 100);

        // If the new volume is the same as the current volume, do nothing
        if (_settings.MusicVolume == musicVolume)
        {
            return;
        }

        // Update the music volume in the settings
        _settings.MusicVolume = musicVolume;

        // Set the audio bus volume using the new music volume
        AudioPlayer.Instance.SetMusicBusVolume(musicVolume);

        // Save the settings
        SaveSettingsToFile();
    }

    /// <summary>
    /// Updates the sound effects volume with the specified value.
    /// </summary>
    /// <param name="sfxVolume">The new sound effects volume level, clamped between 0 and 100.</param>
    public void UpdateSfxVolume(float sfxVolume)
    {
        // Clamp the sound effects volume between 0 and 100
        sfxVolume = Math.Clamp(sfxVolume, 0, 100);

        // If the new volume is the same as the current volume, do nothing
        if (_settings.SoundEffectsVolume == sfxVolume)
        {
            return;
        }

        // Update the sound effects volume in the settings
        _settings.SoundEffectsVolume = sfxVolume;

        // Set the audio bus volume using the new sound effects volume
        AudioPlayer.Instance.SetSfxBusVolume(sfxVolume);

        // Save the settings
        SaveSettingsToFile();
    }

    /// <summary>Stores the fullscreen preference and applies its window mode.</summary>
    public void UpdateFullScreenOn(bool isFullScreenOn)
    {
        if (_settings.FullScreenOn == isFullScreenOn)
        {
            return;
        }
        _settings.FullScreenOn = isFullScreenOn;
        SetScreenWindowMode();
        SaveSettingsToFile();
    }

    private void SetScreenWindowMode()
    {
        if (_settings.FullScreenOn)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        }
        else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }
    }

    /// <summary>Returns the saved music volume percentage.</summary>
    public float GetMusicVolume()
    {
        return _settings.MusicVolume;
    }

    /// <summary>Returns the saved effects volume percentage.</summary>
    public float GetSoundEffectVolume()
    {
        return _settings.SoundEffectsVolume;
    }

    /// <summary>Returns whether fullscreen is enabled.</summary>
    public bool GetFullScreenOn()
    {
        return _settings.FullScreenOn;
    }

    /// <summary>Returns whether the intro has been marked as seen.</summary>
    public bool GetHasSeenIntro()
    {
        return _settings.HasSeenIntro;
    }

    /// <summary>Updates and persists the intro completion flag.</summary>
    public void SetHasSeenIntro(bool hasSeenIntro)
    {
        if (_settings.HasSeenIntro == hasSeenIntro)
        {
            return;
        }
        _settings.HasSeenIntro = hasSeenIntro;
        SaveSettingsToFile();
    }
}

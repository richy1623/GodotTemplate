using System;
using System.Collections.Generic;
using Godot;

public partial class AudioPlayer : Node
{
    // This node is an autoload. Other systems use the singleton to switch the
    // shared title, gameplay, and death music players without owning the audio scene.
    public static AudioPlayer Instance { get; private set; }
    public static readonly StringName NoDefaultClickSfxGroup = new("NoDefaultClickSfx");
    private static readonly StringName ConnectedButtonSfxMeta = new(
        "_audio_player_click_sfx_connected"
    );

    private int musicBusIndex;
    private int sfxBusIndex;
    private AudioStreamPlayer _titleMusicPlayer;
    private AudioStreamPlayer _gameMusicPlayer;

    private AudioStreamPlayer _deathMusicPlayer;
    private AudioStreamPlayer _buttonClickPlayer;

    private AudioStreamPlayer _currentMusicPlayer;
    private readonly Dictionary<AudioStreamPlayer, Tween> _musicTweens = [];

    public override void _Ready()
    {
        musicBusIndex = AudioServer.GetBusIndex("Music");
        sfxBusIndex = AudioServer.GetBusIndex("Sfx");
        Instance = this;
        _titleMusicPlayer = GetNode<AudioStreamPlayer>("TitleMusicPlayer");
        _gameMusicPlayer = GetNode<AudioStreamPlayer>("GameMusicPlayer");
        _deathMusicPlayer = GetNode<AudioStreamPlayer>("DeathMusicPlayer");
        _buttonClickPlayer = GetNode<AudioStreamPlayer>("ButtonClickPlayer");

        SetMusicBusVolume(SettingsManager.Instance.GetMusicVolume());
        SetSfxBusVolume(SettingsManager.Instance.GetSoundEffectVolume());

        GetTree().NodeAdded += OnNodeAdded;
        ConnectExistingButtons(GetTree().Root);
    }

    public override void _ExitTree()
    {
        GetTree().NodeAdded -= OnNodeAdded;
    }

    private void ConnectExistingButtons(Node root)
    {
        if (root is BaseButton button)
        {
            ConnectButtonClickSfx(button);
        }

        foreach (Node child in root.GetChildren())
        {
            ConnectExistingButtons(child);
        }
    }

    private void OnNodeAdded(Node node)
    {
        if (node is BaseButton button)
        {
            ConnectButtonClickSfx(button);
        }
    }

    private void ConnectButtonClickSfx(BaseButton button)
    {
        if (button.IsInGroup(NoDefaultClickSfxGroup))
        {
            return;
        }

        if (button.HasMeta(ConnectedButtonSfxMeta))
        {
            return;
        }

        button.SetMeta(ConnectedButtonSfxMeta, true);
        button.Pressed += () => PlayButtonClickSfx();
    }

    private void TransitionMusicPlayer(AudioStreamPlayer nextAudioStreamPlayer)
    {
        // Cancel any older fade for the player being activated. Otherwise an
        // earlier fade-out can stop a track after it has been selected again.
        CancelMusicTween(nextAudioStreamPlayer);

        if (_currentMusicPlayer != null && _currentMusicPlayer != nextAudioStreamPlayer)
        {
            FadeMusicOut(_currentMusicPlayer);
        }
        FadeMusicIn(nextAudioStreamPlayer);

        _currentMusicPlayer = nextAudioStreamPlayer;
    }

    private void FadeMusicIn(AudioStreamPlayer audioStreamPlayer, double duration = 3)
    {
        CancelMusicTween(audioStreamPlayer);

        if (SettingsManager.Instance.GetMusicVolume() == 0)
        {
            audioStreamPlayer.VolumeDb = 0;
            audioStreamPlayer.Play();
            return;
        }

        audioStreamPlayer.StreamPaused = false;
        audioStreamPlayer.VolumeDb = -20;
        Tween volumeTweener = GetTree().CreateTween();
        _musicTweens[audioStreamPlayer] = volumeTweener;
        volumeTweener.TweenProperty(
            audioStreamPlayer,
            "volume_db",
            VolumeSettingToDb(SettingsManager.Instance.GetMusicVolume()),
            duration
        ).SetTrans(Tween.TransitionType.Circ);
        volumeTweener.SetPauseMode(Tween.TweenPauseMode.Process);
        volumeTweener.Finished += () => RemoveMusicTween(audioStreamPlayer, volumeTweener);
        audioStreamPlayer.Play();
    }

    private void FadeMusicOut(AudioStreamPlayer audioStreamPlayer, double duration = 1.5)
    {
        CancelMusicTween(audioStreamPlayer);

        if (SettingsManager.Instance.GetMusicVolume() == 0)
        {
            audioStreamPlayer.Stop();
            return;
        }

        Tween volumeTweener = GetTree().CreateTween();
        _musicTweens[audioStreamPlayer] = volumeTweener;
        volumeTweener.TweenProperty(audioStreamPlayer, "volume_db", -15, duration)
            .SetTrans(Tween.TransitionType.Quint);
        volumeTweener.SetPauseMode(Tween.TweenPauseMode.Process);
        volumeTweener.Finished += () =>
        {
            if (RemoveMusicTween(audioStreamPlayer, volumeTweener))
            {
                audioStreamPlayer.Stop();
            }
        };
    }

    private void CancelMusicTween(AudioStreamPlayer audioStreamPlayer)
    {
        if (!_musicTweens.TryGetValue(audioStreamPlayer, out Tween tween))
        {
            return;
        }

        _musicTweens.Remove(audioStreamPlayer);
        tween.Kill();
    }

    private bool RemoveMusicTween(AudioStreamPlayer audioStreamPlayer, Tween tween)
    {
        if (
            !_musicTweens.TryGetValue(audioStreamPlayer, out Tween activeTween)
            || !ReferenceEquals(activeTween, tween)
        )
        {
            return false;
        }

        _musicTweens.Remove(audioStreamPlayer);
        return true;
    }

    /// <summary>Applies the saved music percentage to the Music bus.</summary>
    public void SetMusicBusVolume(float musicVolume)
    {
        if (musicVolume == 0)
        {
            AudioServer.SetBusMute(musicBusIndex, true);
            return;
        }
        AudioServer.SetBusMute(musicBusIndex, false);
        // Slightly reducing audio so when SFX is matched with Music SFX is slightly louder
        AudioServer.SetBusVolumeDb(musicBusIndex, VolumeSettingToDb(Math.Max(musicVolume - 5, 0)));
    }

    /// <summary>Applies the saved effects percentage to the Sfx bus.</summary>
    public void SetSfxBusVolume(float sfxVolume)
    {
        if (sfxVolume == 0)
        {
            AudioServer.SetBusMute(sfxBusIndex, true);
            return;
        }
        AudioServer.SetBusMute(sfxBusIndex, false);
        AudioServer.SetBusVolumeDb(sfxBusIndex, VolumeSettingToDb(sfxVolume));
    }

    /// <summary>Fades in the title track unless it is already active.</summary>
    public void PlayTitleMusic()
    {
        if (_titleMusicPlayer.Playing)
        {
            return;
        }
        TransitionMusicPlayer(_titleMusicPlayer);
    }

    /// <summary>Fades in the gameplay track unless it is already active.</summary>
    public void PlayGameMusic()
    {
        if (_gameMusicPlayer.Playing)
        {
            return;
        }
        TransitionMusicPlayer(_gameMusicPlayer);
    }

    /// <summary>Fades in the death track unless it is already active.</summary>
    public void PlayDeathMusic()
    {
        if (_deathMusicPlayer.Playing)
        {
            return;
        }
        TransitionMusicPlayer(_deathMusicPlayer);
    }

    /// <summary>Plays the default button click sound effect if a stream is assigned.</summary>
    public void PlayButtonClickSfx()
    {
        if (_buttonClickPlayer.Stream == null)
        {
            return;
        }
        _buttonClickPlayer.Play();
    }

    /// <summary>Pauses the currently selected music player without losing its position.</summary>
    public void PauseCurrentAudioStreamPlayer()
    {
        if (_currentMusicPlayer != null)
        {
            _currentMusicPlayer.StreamPaused = true;
        }
    }

    /// <summary>Resumes the currently selected music player from its paused position.</summary>
    public void UnPauseCurrentAudioStreamPlayer()
    {
        if (_currentMusicPlayer != null)
        {
            _currentMusicPlayer.StreamPaused = false;
        }
    }

    /// <summary>Restarts the currently selected music player from its beginning.</summary>
    public void RestartCurrentAudioStreamPlayer()
    {
        if (_currentMusicPlayer != null)
        {
            CancelMusicTween(_currentMusicPlayer);
            _currentMusicPlayer.StreamPaused = false;
            _currentMusicPlayer.Stop();
            _currentMusicPlayer.Play();
        }
    }

    private static float VolumeSettingToDb(float volumeSetting)
    {
        // Settings are stored as a 0-100 percentage, while Godot audio buses use dB.
        return Mathf.LinearToDb(volumeSetting / 100);
    }
}

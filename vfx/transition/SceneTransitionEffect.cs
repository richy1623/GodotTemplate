using System;
using Godot;

public partial class SceneTransitionEffect : ColorRect
{
    // The tween is reused so a new transition can cancel an in-progress one.
    private Tween _tween;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        StartTransition(Colors.Black);
    }

    /// <summary>Runs the cover, scene-change, and reveal animation.</summary>
    public void StartTransition(Color transitionColor, double duration = 3)
    {
        SelfModulate = Colors.Transparent;
        Modulate = Colors.White;

        _tween?.Kill();
        _tween = CreateTween();

        double rampUpDuration = duration * 2 / 3;
        double rampDownDuration = duration - rampUpDuration;

        // Ramp up covers the screen and emits the scene-change signal; ramp down
        // reveals the new scene and emits the final animation-complete signal.
        _tween.TweenProperty(this, "self_modulate", transitionColor, rampUpDuration);
        _tween.TweenCallback(
            Callable.From(() => EmitSignal(SignalName.SceneTransitionRampUpComplete))
        );

        _tween.Chain();
        _tween.TweenProperty(this, "modulate", Colors.Transparent, rampDownDuration);

        _tween.Finished += () => EmitSignal(SignalName.SceneTransitionAnimationComplete);
    }

    [Signal]
    public delegate void SceneTransitionAnimationCompleteEventHandler();

    [Signal]
    public delegate void SceneTransitionRampUpCompleteEventHandler();
}

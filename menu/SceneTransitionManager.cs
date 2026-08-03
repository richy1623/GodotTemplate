using System;
using Godot;

public partial class SceneTransitionManager : CanvasLayer
{
    // Autoload that owns the one reusable full-screen transition effect.
    public static SceneTransitionManager Instance { get; private set; }

    private SceneTransitionEffect _sceneTransitionEffect;
    private PackedScene _pendingScene;

    public override void _Ready()
    {
        _sceneTransitionEffect = GetNode<SceneTransitionEffect>("SceneTransitionEffect");
        _sceneTransitionEffect.SceneTransitionRampUpComplete += OnSceneTransitionRampUpComplete;
        _sceneTransitionEffect.SceneTransitionAnimationComplete +=
            SceneTransitionAnimationComplete;
        Instance = this;
    }

    /// <summary>Transitions to a scene using the default white effect.</summary>
    public void TransitionScene(PackedScene sceneToTransitionTo)
    {
        TransitionScene(sceneToTransitionTo, Colors.White);
    }

    /// <summary>Transitions to a scene using the supplied effect color.</summary>
    public void TransitionScene(PackedScene sceneToTransitionTo, Color bubbleColor)
    {
        if (sceneToTransitionTo == null)
        {
            GD.PushError("Cannot transition to a null scene.");
            return;
        }

        _pendingScene = sceneToTransitionTo;
        GetTree().Paused = false;

        // Ramp-up means the screen is fully covered, so overlays can be removed
        // and the new scene can be loaded without exposing an intermediate frame.
        _sceneTransitionEffect.Show();
        _sceneTransitionEffect.StartTransition(bubbleColor);
    }

    private void OnSceneTransitionRampUpComplete()
    {
        if (_pendingScene == null)
        {
            return;
        }

        PackedScene sceneToTransitionTo = _pendingScene;
        _pendingScene = null;
        UiOverlayManager.Instance.CloseAll();

        Error result = GetTree().ChangeSceneToPacked(sceneToTransitionTo);
        if (result != Error.Ok)
        {
            GD.PushError($"Could not change scene: {result}");
        }
    }

    private void SceneTransitionAnimationComplete()
    {
        // The effect is hidden only after its ramp-down has finished. Consumers can
        // await this signal when they need to know the visual transition is complete.
        UiOverlayManager.Instance.CloseAll();
        _sceneTransitionEffect.Hide();
        EmitSignal(SignalName.SceneTransitionComplete);
    }

    [Signal]
    public delegate void SceneTransitionCompleteEventHandler();
}

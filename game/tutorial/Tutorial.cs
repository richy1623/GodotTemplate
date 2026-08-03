using System;
using System.Linq;
using Godot;
using Godot.Collections;

public partial class Tutorial : CanvasLayer
{
    // Buttons stay disabled while this tutorial owns the interaction flow. The
    // individual TutorialEvent entries selectively re-enable their own targets.
    [Export]
    public Array<BaseButton> ButtonsRelevantToTutorial = [];

    [Export]
    public TutorialSceneType TutorialSceneType;

    public Array<TutorialEvent> TutorialEvents = [];

    public override void _Ready()
    {
        // TutorialEvent nodes are ordered by their scene-tree order, which defines
        // the order in which the tutorial is presented.
        TutorialEvents = new Godot.Collections.Array<TutorialEvent>(
            GetChildren().Where(child => child is TutorialEvent).Cast<TutorialEvent>()
        );

        foreach (TutorialEvent tutorialEvent in TutorialEvents)
        {
            tutorialEvent.Hide();
        }

        if (!SaveManager.Instance.SaveData.TutorialsCompleted.Contains(TutorialSceneType))
        {
            // The tutorial is shown only once per TutorialSceneType; completed
            // tutorials remove themselves on the next scene load.
            StartTutorial();
            Visible = true;
        }
        else
        {
            CallDeferred(Node.MethodName.QueueFree);
        }
    }

    /// <summary>Runs each configured event and records completion afterward.</summary>
    public async void StartTutorial()
    {
        // Each event must emit TutorialEventComplete before the next event starts.
        // CallDeferred gives the event a frame to finish its visibility/setup work.
        foreach (BaseButton button in ButtonsRelevantToTutorial)
        {
            button.Disabled = true;
        }

        foreach (TutorialEvent tutorialEvent in TutorialEvents)
        {
            tutorialEvent.Show();
            tutorialEvent.CallDeferred(TutorialEvent.MethodName.StartTutorialEvent);
            await ToSignal(tutorialEvent, TutorialEvent.SignalName.TutorialEventComplete);
            tutorialEvent.Hide();
        }

        foreach (BaseButton button in ButtonsRelevantToTutorial)
        {
            button.Disabled = false;
        }

        SaveManager.Instance.CompleteTutorialScene(TutorialSceneType);
    }
}

// Extend this enum with one value per tutorial scene that should have independent
// completion state in SaveData.
public enum TutorialSceneType { }

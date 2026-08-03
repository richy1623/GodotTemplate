using Godot;
using Godot.Collections;

[Tool] // Keeps exported tutorial text/button visibility updated in the editor.
public partial class TutorialEvent : Control
{
    // The setter is needed because exported values can change while the scene is
    // open in the editor, before _Ready has assigned the label reference.
    [Export(PropertyHint.MultilineText)]
    public string TutorialText
    {
        get => _tutorialText;
        set
        {
            _tutorialText = value;
            UpdateLabelText();
        }
    }
    private string _tutorialText = "";

    [Export]
    public Array<BaseButton> ButtonsRelevantToTutorial = [];

    // These controls are pulsed to show the player where to look or click.
    [Export]
    public Array<CanvasItem> AreasOfInterest = [];

    [Export]
    public Array<ColorRect> DisableAreasToRemove = [];

    public bool _includeContinueButton = false;

    [Export]
    public bool IncludeContinueButton
    {
        get => _includeContinueButton;
        set
        {
            _includeContinueButton = value;

            Button button = GetNodeOrNull<Button>("Button");
            if (button == null)
            {
                return;
            }
            button.Visible = _includeContinueButton;
        }
    }

    private Label _tutorialTextLabel;
    private Tween _modulateTween;
    private bool _startedTutorialEvent;

    public override void _Ready()
    {
        _startedTutorialEvent = false;
        _tutorialTextLabel = GetNodeOrNull<Label>("PanelContainer/MarginContainer/Prompt");
        UpdateLabelText();
    }

    private void UpdateLabelText()
    {
        if (_tutorialTextLabel != null)
        {
            _tutorialTextLabel.Text = _tutorialText;
        }
    }

    /// <summary>Shows this event's highlights and waits for completion input.</summary>
    public void StartTutorialEvent()
    {
        // Starting an event is separate from completing it: the tutorial waits for
        // the Continue button or another connected gameplay signal to call the
        // completion method below.
        _startedTutorialEvent = true;
        _modulateTween?.Kill();

        if (
            (ButtonsRelevantToTutorial == null || ButtonsRelevantToTutorial.Count == 0)
            && (AreasOfInterest == null || AreasOfInterest.Count == 0)
        )
        {
            // Events without a target have no highlight animation to start. They
            // still require an external completion signal if used in a tutorial.
            return;
        }

        foreach (ColorRect disableArea in DisableAreasToRemove)
        {
            disableArea.Visible = false;
        }

        _modulateTween = CreateTween().SetLoops().SetParallel(true);
        foreach (CanvasItem canvas in AreasOfInterest)
        {
            _modulateTween.TweenProperty(
                canvas,
                "modulate",
                new Color(0.635f, 0.58f, 0.902f),
                1.2f
            );
            _modulateTween.Chain().TweenProperty(canvas, "modulate", Colors.White, 1.2f);
        }
        foreach (BaseButton button in ButtonsRelevantToTutorial)
        {
            button.Disabled = false;
            _modulateTween.TweenProperty(
                button,
                "modulate",
                new Color(0.635f, 0.58f, 0.902f),
                1.2f
            );
            _modulateTween.Chain().TweenProperty(button, "modulate", Colors.White, 1.2f);
        }
    }

    /// <summary>Stops highlighting and signals that this event is complete.</summary>
    public void OnTutorialCompletionEventReceived()
    {
        // Skip if not yet visible, it means another event triggered when we weren't wanting to exit
        if (!_startedTutorialEvent)
        {
            return;
        }

        _modulateTween?.Kill();
        foreach (BaseButton button in ButtonsRelevantToTutorial)
        {
            button.Modulate = Colors.White;
        }
        foreach (CanvasItem canvas in AreasOfInterest)
        {
            canvas.Modulate = Colors.White;
        }
        EmitSignal(SignalName.TutorialEventComplete);
    }

    [Signal]
    public delegate void TutorialEventCompleteEventHandler();
}

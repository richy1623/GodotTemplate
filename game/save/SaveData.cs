using Godot;
using Godot.Collections;

public partial class SaveData : Resource
{
    // Enum values identify which tutorial scenes have already been completed.
    // Add one enum member for each tutorial scene that should be remembered.
    [Export]
    public Array<TutorialSceneType> TutorialsCompleted = [];

    /// <summary>Returns a compact diagnostic representation of the save.</summary>
    public override string ToString()
    {
        return $"SaveData {{}}";
    }
}

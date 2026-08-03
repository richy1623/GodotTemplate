using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class SaveManager : Node
{
    // Autoload singleton responsible for the on-disk SaveData resource.
    public static SaveManager Instance { get; private set; }
    private SaveData _saveData;

    // Callers receive a duplicate so UI/gameplay code cannot mutate the manager's
    // live state without going through an explicit manager method.
    public SaveData SaveData => (SaveData)_saveData.Duplicate();

    private readonly string FileName = "user://SaveData.tres";

    public override void _Ready()
    {
        LoadSaveData();
        Instance = this;

        GD.Print(_saveData);
    }

    /// <summary>Writes the current save resource to the user's data directory.</summary>
    public void SaveSaveDataToFile()
    {
        // Godot's user:// path keeps save data outside the exported project files.
        Error result = ResourceSaver.Save(_saveData, FileName);
        if (result != Error.Ok)
        {
            GD.PushError($"Could not save game data to {FileName}: {result}");
        }
    }

    /// <summary>Loads the existing save or creates default data when absent.</summary>
    public void LoadSaveData()
    {
        if (ResourceLoader.Exists(FileName))
        {
            _saveData = ResourceLoader.Load<SaveData>(FileName);

            if (_saveData == null)
            {
                GD.PushWarning($"Could not load save data from {FileName}; using defaults.");
                _saveData = new();
            }
        }
        else
        {
            _saveData = new();
        }

        _saveData.TutorialsCompleted ??= [];
    }

    /// <summary>Replaces progress with defaults and persists the reset.</summary>
    public void ResetSaveData()
    {
        _saveData = new();
        SaveSaveDataToFile();
    }

    /// <summary>Records a tutorial as completed, if it is not already recorded.</summary>
    public void CompleteTutorialScene(TutorialSceneType tutorialSceneType)
    {
        if (_saveData.TutorialsCompleted.Contains(tutorialSceneType))
        {
            return;
        }

        _saveData.TutorialsCompleted.Add(tutorialSceneType);
        SaveSaveDataToFile();
    }

    /// <summary>Clears all recorded tutorial completions.</summary>
    public void ResetTutorial()
    {
        _saveData.TutorialsCompleted = [];
        SaveSaveDataToFile();
    }
}

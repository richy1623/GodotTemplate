using System;
using System.Collections.Generic;
using Godot;

public partial class UiOverlayManager : CanvasLayer
{
    // Autoload stack for menus that should appear above the current scene while
    // gameplay is paused (for example pause -> settings).
    public static UiOverlayManager Instance { get; private set; }

    private readonly List<Control> _stack = [];
    private double _engineTimeScale = 1;

    [Export]
    private Control OverlayRoot;

    public override void _Ready()
    {
        Instance = this;
        // Layer = -10;
    }

    /// <summary>Adds a menu to the paused overlay stack.</summary>
    public void Open(PackedScene menuScene)
    {
        Control menu = menuScene.Instantiate<Control>();
        menu.ProcessMode = ProcessModeEnum.WhenPaused;

        // if (_stack.Count > 0)
        // {
        //     _stack[^1].Hide();
        // }

        AddChild(menu);
        _stack.Add(menu);
        // Menus may QueueFree themselves (Back/Main Menu). TreeExited keeps the
        // stack and pause state correct even when that happens outside CloseTop.
        menu.TreeExited += () => RemoveStackElement(menu);

        GetTree().Paused = true;
    }

    private void RemoveStackElement(Control node)
    {
        if (_stack.Count == 0 || node == null)
            return;

        _stack.Remove(node); // safe to call even if already removed by CloseAll

        if (_stack.Count == 0)
            GetTree().Paused = false;
        else
            _stack[^1].Show();
    }

    /// <summary>Closes the most recently opened overlay.</summary>
    public void CloseTop()
    {
        if (_stack.Count == 0)
            return;

        var top = _stack[^1];
        _stack.RemoveAt(_stack.Count - 1);
        top.QueueFree();

        if (_stack.Count == 0)
            GetTree().Paused = false;
        else
            _stack[^1].Show();
    }

    /// <summary>Closes every overlay and resumes the scene.</summary>
    public void CloseAll()
    {
        // Copy first because QueueFree emits TreeExited later, after the stack has
        // already been cleared intentionally.
        var copy = new List<Control>(_stack);
        _stack.Clear();
        GetTree().Paused = false;

        foreach (var item in copy)
            item.QueueFree();
    }
}

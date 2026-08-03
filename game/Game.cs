using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

public partial class Game : Node2D
{
    // Central scene reference used by menu/navigation code when entering gameplay.
    // Keeping the load here avoids duplicating the res:// path at each call site.
    public static readonly PackedScene GameScene = GD.Load<PackedScene>("res://game/Game.tscn");

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("Pause"))
        {
            MenuManager.Instance.OpenPauseMenu();
        }
    }
}

using Godot;
using System;

[GlobalClass] public partial class Defend : CardScriptResource
{
    [Export] public int Defense { get; set; } = 0;

    public override void Action(Card card, CardSystem cardSystem)
    {
        GD.Print("Defend Card Played" + Defense);
    }
}

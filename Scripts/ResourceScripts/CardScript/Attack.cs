using Godot;
using System;

[GlobalClass] public partial class Attack : CardScriptResource
{
    [Export] public int Damage { get; set; } = 0;

    public override void Action(Card card, CardSystem cardSystem)
    {
        GD.Print("Attack Card Played" + Damage);
    }
}

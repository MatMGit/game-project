using Godot;
using System;

[GlobalClass] public partial class Goblin : EntityScriptResource
{
    [Export] public int Damage { get; set; } = 10;

    public override void Action(Entity entity, CombatSystem combatSystem)
    {
        GD.Print("Goblin Attacks" + Damage);
    }
}

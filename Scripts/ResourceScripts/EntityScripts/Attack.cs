namespace gameproject.Scripts.ResourceScripts.EntityScripts;
using Godot;
using System;

[GlobalClass] public partial class Attack : EntityScriptResource
{
    [Export] public int Damage { get; set; }

    public override void Action(Entity entity, CardSystem cardSystem)
    {
        Entity target = null;
        foreach (Node child in cardSystem.EntitySystem.GetChildren()) // first hero in entity delete later
        {
            if (child is Entity Entity && Entity.EntityData.Team == Team.Hero)
            {
                target = Entity;
                break;
            }
        }
        cardSystem.CombatSystem.HurtTarget(target, Damage);
    }
}
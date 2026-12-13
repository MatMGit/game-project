using Godot;
using System;
using System.Runtime.ExceptionServices;

[GlobalClass] public partial class Attack : CardScriptResource
{
    [Export] public int Damage { get; set; } = 0;


    public override void Action(Card card, CardSystem cardSystem)
    {
        Entity target = null;
        foreach (Node child in cardSystem.EntitySystem.GetChildren()) // first enemy in entity delete later
        {
            if (child is Entity entity && entity.EntityData.Team == Team.Enemy)
            {
                target = entity;
                break;
            }
        }
        if (target != null)
        {
            cardSystem.CombatSystem.HurtTarget(target, Damage);
        }
    }
}
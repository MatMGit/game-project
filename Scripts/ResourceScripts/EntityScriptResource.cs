using Godot;
using System;

[GlobalClass] public abstract partial class EntityScriptResource : Resource
{
    public abstract void Action(Entity entity, CombatSystem combatSystem);
}

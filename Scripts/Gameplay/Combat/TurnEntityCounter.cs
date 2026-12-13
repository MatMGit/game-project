using Godot;
using System;

public abstract class TurnEntityCounter
{
    public abstract int TurnCount(CombatSystem combatSystem, Card card, Entity entity);
}

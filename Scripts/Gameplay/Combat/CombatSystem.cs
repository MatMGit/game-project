using Godot;
using System;

public partial class CombatSystem
{
	public int TurnTime = 0;
	public void HurtTarget(Entity Target, int Damage)
	{
		Target.Hurt(Damage);
	}
}

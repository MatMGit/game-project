using Godot;
using System;

public partial class CombatSystem
{
	public void HurtTarget(Entity Target, int Damage)
	{
		Target.Hurt(Damage);
	}
	
}

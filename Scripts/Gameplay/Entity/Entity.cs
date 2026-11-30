using Godot;
using System;
using System.ComponentModel;

[GlobalClass] public partial class Entity : Node2D
{
	private int Health;
	public readonly EntityStatResource entityStatResource;
	public Entity(EntityStatResource entityStatResource)
	{
		this.entityStatResource = entityStatResource;
		Health = entityStatResource.Health;
	}
	public void Hurt(int Damage)
	{
		Health -= Damage;
		if (Health <= 0)
		{
			QueueFree();
		}
	}
}

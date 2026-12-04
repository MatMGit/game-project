using Godot;
using System;
using System.ComponentModel;

[GlobalClass] public partial class Entity : Node2D
{
	private int _health;
	public readonly EntityStatResource EntityData;
	public Entity(EntityStatResource entityStatResource) // Set initial stats
	{
		this.EntityData = entityStatResource;
		_health = entityStatResource.Health;
        Scale = entityStatResource.Scale;
	}
	public void Hurt(int damage)
	{
		_health -= damage;
		if (_health <= 0)
		{
			QueueFree();
		}
	}
}

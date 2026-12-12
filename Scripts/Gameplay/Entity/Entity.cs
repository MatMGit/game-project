using Godot;
using System;
using System.ComponentModel;

[GlobalClass] public partial class Entity : Node2D
{
	private int _health;
	private Team _team;
	public readonly EntityStatResource EntityData;
	public Entity(EntityStatResource entityStatResource) // Set initial stats
	{
		this.EntityData = entityStatResource;
		_health = entityStatResource.Health;
        _team = entityStatResource.Team;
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

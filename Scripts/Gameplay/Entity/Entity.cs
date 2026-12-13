using Godot;
using System;
using System.ComponentModel;

[GlobalClass] public partial class Entity : Node2D
{
	private int _health;
	public Team _team;
	public readonly EntityStatResource EntityData;
	private EntitySystem EntitySystem;
	public Entity(EntityStatResource entityStatResource) // Set initial stats
	{
		this.EntityData = entityStatResource;
		_health = entityStatResource.Health;
        _team = entityStatResource.Team;
        Scale = entityStatResource.Scale;
	}
    public int GetHealth()
    {
	    return _health;
    }
	public void Hurt(int damage)
	{
        
		_health -= damage;
		EntityRenderSystem.GetInstance().UpdateHealth(this);
        GD.Print(_health + "/" + EntityData.Health); 
		if (_health <= 0)
		{
			QueueFree();
		}
	}
}

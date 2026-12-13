using Godot;
using System;
using System.ComponentModel;
using gameproject.Scripts.Rendering;

[GlobalClass] public partial class Entity : Node2D
{
	public TurnEntityCounter TurnEntityCounter;
	private int _health;
	public readonly Team _team;
	public readonly EntityStatResource EntityData;
	public CardSystem CardSystem;
	public Entity(EntityStatResource entityStatResource) // Set initial stats
	{
		this.EntityData = entityStatResource;
		_health = entityStatResource.Health;
        _team = entityStatResource.Team;
        Scale = entityStatResource.Scale;
        TurnEntityCounter = new OneInN(2);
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
			Kill();
		}
	}

	public void Kill()
	{
        QueueFree();
        CardSystem.EntitySystem.RemoveFromGame(this, CardSystem);
	}
    public void SetCardSystem(CardSystem cardSystem)
    {
	    this.CardSystem = cardSystem;
    }
}
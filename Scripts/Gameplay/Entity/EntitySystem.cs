using Godot;
using System;
using System.Collections.Generic;
using gameproject.Scripts.Rendering;

public partial class EntitySystem : Node2D
{
	[Export] public EntitySpawnResource EntitySpawn { get; set; }
    [Export] public CardSystem cardSystem { get; set; }
    private List<Entity> Entities = new();
	public CombatSystem CombatSystem;
	public override void _Ready()
	{
        EntityRenderSystem.GetInstance().Init(this);
        BeginGame();
	}
	public void BeginGame()
	{
		foreach (EntityStatResource entityData in EntitySpawn.EntitySpawn)
		{
			Entity entity = new Entity(entityData);
            
			EntityRenderSystem.GetInstance().SpawnEntity(entity);
			AddToGame(entity, cardSystem);
            EntityRenderSystem.GetInstance().SetTeamSides(entity); // fix this later
		}
	}

	public void AddToGame(Entity entity, CardSystem cardSystem)
	{
        Entities.Add(entity);
		entity.SetCardSystem(cardSystem);
	}
    	public void RemoveFromGame(Entity entity, CardSystem cardSystem)
	{
        Entities.Remove(entity);
        entity.SetCardSystem(null);
	}
    
	public List<Entity> GetEntities()
	{
		return new(Entities);
	}
}
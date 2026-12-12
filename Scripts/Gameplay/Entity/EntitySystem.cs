using Godot;
using System;

public partial class EntitySystem : Node2D
{
	[Export] public EntitySpawnResource EntitySpawn { get; set; }
    
	private Entity _entity;
    public EntityManager EntityManager;
    
	public override void _Ready()
	{
        EntityManager = new EntityManager();
        EntityRenderSystem.GetInstance().Init(this);
        BeginGame();
	}
	public void BeginGame()
	{
		foreach (EntityStatResource entityData in EntitySpawn.EntitySpawn)
		{
			Entity entity = new Entity(entityData);
            
			EntityRenderSystem.GetInstance().SpawnEntity(entity);
            EntityRenderSystem.GetInstance().SetTeamSides(entity);
		}
	}
}
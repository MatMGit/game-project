using Godot;
using System;

public partial class EntitySystem : Node2D
{
	[Export] public EntitySpawnResource EntitySpawn { get; set; }
	public CombatSystem CombatSystem;
    private Entity _entity;
    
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
            EntityRenderSystem.GetInstance().SetTeamSides(entity);
		}

		CombatSystem = new();
		int turnTime = CombatSystem.TurnTime;
		GD.Print("Turn: " + turnTime);
	}
}
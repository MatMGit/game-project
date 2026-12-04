using Godot;
using System;
public class EntityRenderSystem
{
    private EntitySystem _entitySystem;
    public void Init(EntitySystem entitySystem)
    {
        _entitySystem = entitySystem;
    }
    public void SpawnEntity(Entity entity)
    {
        Sprite2D newEntity = new Sprite2D(); // Create node
        newEntity.Texture = entity.EntityData.EntityImage; // Set image
        newEntity.Scale = entity.EntityData.Scale; // Set scale
        _entitySystem.AddChild(newEntity); // Add to scene
    }
   
    private static readonly EntityRenderSystem Instance = new EntityRenderSystem();
    public static EntityRenderSystem GetInstance()
    {
        return Instance;
    }
    private EntityRenderSystem()
    {

    }
}
using Godot;
using System;
using System.Collections.Generic;

public class EntityRenderSystem
{
    private EntitySystem _entitySystem;
    private Dictionary<Team, List<Entity>> _teams = new();
    private List<Entity> _heroList;
    private List<Entity> _enemyList;

    private int _teamCount = 2; // for now only 2 teams hero and enemy // private Dictionary<Team, List<Entity>> _teams = new();
    public void Init(EntitySystem entitySystem)
    {
        _entitySystem = entitySystem;
        _teams[Team.Hero] = _heroList;
        _teams[Team.Enemy] = _enemyList;
    }
    public void SpawnEntity(Entity entity)
    {
        _entitySystem.AddChild(entity); // create child node
        Sprite2D newEntity = new Sprite2D(); // create sprite node
        newEntity.Texture = entity.EntityData.EntityImage; // Set image
        newEntity.Scale = entity.EntityData.Scale; // Set scale
        entity.AddChild(newEntity); // Add sprite to entity node
    }
    public void SetTeamSides(Entity entity) // only runs once at beginning combat
    {
        // Check how many teams are there later?
        int teamNumber = (int)entity.EntityData.Team;
        int entityY = -230;
        int windowSizeX = DisplayServer.WindowGetSize().X; // Bug when resizing game window // ignore for now
        int maxTeamWidth = 700;
        int teamWidth = windowSizeX / _teamCount;
        teamWidth = Math.Min(teamWidth, maxTeamWidth);
        Vector2 entityPosition = new Vector2(teamNumber * teamWidth - teamWidth / 2f - windowSizeX / 2f, entityY); // assume correct math
        SetEntityPosition(entity, entityPosition);
    }

    public void SetEntityPosition(Entity entity, Vector2 entityPosition) // to do later
    {

        /*
        for (int i = 1; i < _teamCount; i++) // Check how many teams exists later
        {
            // check EntitySpawn list from EntitySystem.cs if Team enum match i, add to _teams dictionary
            foreach (EntityStatResource entityData in _entitySystem.EntitySpawn.EntitySpawn)
            {
                if ((int)entity.EntityData.Team == _teamCount)
                {
                    _heroList.Add(entity);
                };

            }


            {
                return;
            }
        }
        */
        entity.Position = entityPosition;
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
using Godot;
using System;
using System.Collections.Generic;

public class EntityRenderSystem
{
    private EntitySystem _entitySystem;
    private Dictionary<Team, List<Entity>> _teams = new();
    private Dictionary<Entity, ProgressBar> _healthbar = new();
    private int _teamCount = 2; // for now only 2 teams hero and enemy // private Dictionary<Team, List<Entity>> _teams = new();
    public void Init(EntitySystem entitySystem)
    {
        _entitySystem = entitySystem;
    }
    public void SpawnEntity(Entity entity)
    {
        _entitySystem.AddChild(entity); // create child node
        Sprite2D newEntity = new(); // create sprite node
        newEntity.Texture = entity.EntityData.EntityImage; // Set image
        newEntity.Scale = entity.EntityData.Scale; // Set scale
        entity.AddChild(newEntity); // Add sprite to entity node
        
        ProgressBar healthBar = new(); // add health bar
        healthBar.MaxValue = entity.EntityData.Health;
        healthBar.Value = healthBar.MaxValue;
        healthBar.Position = new Vector2(entity.Position.X - 150, 120/entity.EntityData.Scale.Y); // change so it works with scaling later
        healthBar.Scale = new Vector2(1/entity.EntityData.Scale.X, 1/entity.EntityData.Scale.Y); // normalize
        healthBar.Size += new Vector2(150, 15); // double x position to offset
        StyleBoxFlat healthBarBox = new();
        healthBarBox.SetBorderWidthAll(3);
        healthBarBox.BorderColor = new Color(0f, 0f, 0f);
        healthBarBox.BgColor = new Color(0.85f, 0.1f, 0.1f);
        healthBar.AddThemeStyleboxOverride("fill", healthBarBox);
        _healthbar[entity] = healthBar;
        entity.AddChild(healthBar);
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

    public void UpdateHealth(Entity entity)
    {
        ProgressBar healthBar = _healthbar[entity];
        healthBar.Value = entity.GetHealth();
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
using Godot;
using System;

[GlobalClass] public partial class EntitySpawnResource : Resource
{
    [Export] public EntityStatResource[] EntitySpawn { get; set; } = null;
}

using Godot;
using System;

[GlobalClass] public partial class EntityStatResource : Resource
{
	[Export] public String EntityName { get; set; } = "";
	[Export] public int Health { get; set; } = 0;
    [Export(PropertyHint.Link)] public Vector2 Scale { get; set; } = new Vector2(1.0f, 1.0f);
	[Export] public Texture2D EntityImage { get; set; } = null;
    [Export] public Team Team { get; set; } = Team.None;
	[Export] public EntityScriptResource[] EntityScriptResource { get; set; } = null;
    
}
public enum Team // Team sides
{
	None,
	Hero,
	Enemy
}
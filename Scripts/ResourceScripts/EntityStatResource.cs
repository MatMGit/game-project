using Godot;
using System;

[GlobalClass] public partial class EntityStatResource : Resource
{
	[Export] public String EntityName { get; set; } = "";
	[Export] public int Health { get; set; } = 0;
	[Export] public Texture2D EntityImage { get; set; } = null;
	[Export] public EntityScriptResource[] EntityScriptResource { get; set; } = null;

}

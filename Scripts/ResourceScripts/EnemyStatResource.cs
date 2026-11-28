using Godot;
using System;

[GlobalClass] public partial class EnemyStatResource : Resource
{
	[Export] public String EnemyName { get; set; } = "";
	[Export] public int Health { get; set; } = 0;
	[Export] public Texture2D EnemyImage { get; set;} = null;
}

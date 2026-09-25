using Godot;
using System;

[GlobalClass]
public partial class EnemyResource : Resource
{
	[Export]
	public int Health { get; set; } = 0;
}

using Godot;
using System;

[GlobalClass]
public partial class custom_resource : Resource
{
	[Export]
	public int Health { get; set; } = 0;
}

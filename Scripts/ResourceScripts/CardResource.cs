using Godot;
using System;

[GlobalClass]
public partial class CardResource : Resource
{
	[Export] public String CardName { get; set; } = "";
	[Export] public String CardDescription { get; set; } = "";
	[Export] public int CardCost { get; set; } = 0;
	[Export] public Godot.Collections.Array CardImage { get; set;} = null;
}

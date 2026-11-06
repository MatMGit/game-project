using Godot;
using System;

[GlobalClass] public partial class CardStatResource : Resource // Contains the data for the resource
{
	[Export] public String CardName { get; set; } = "";
	[Export] public CardType CardType { get; set; } = CardType.None;
	[Export] public String CardDescription { get; set; } = "";
	[Export] public int CardCost { get; set; } = 0; 
	[Export] public Texture2D CardImage { get; set;} = null;

}

public enum CardType // CardType list
{
	None,
	Attack,
	Utility,
	Special
}

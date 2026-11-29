using Godot;
using System;
using System.Collections.Generic;

[GlobalClass] public partial class CardStatResource : Resource // Contains the data for the resource
{
	[Export] public String CardName { get; set; } = "";
	[Export] public CardType CardType { get; set; } = CardType.None;
	[Export] public String CardDescription { get; set; } = "";
	[Export] public int CardCost { get; set; } = 0; 
	[Export] public Texture2D CardPortrait { get; set;} = null;
	[Export] public CardScriptResource[] CardScriptResource { get; set; } = null;
	public Texture2D TypeBaseTexture()
	{
		switch (CardType)
		{
			case CardType.None: return GD.Load<Texture2D>("res://Sprites/CardSprites/CardBaseComponent/CardBaseNone.png");
			case CardType.Attack: return GD.Load<Texture2D>("res://Sprites/CardSprites/CardBaseComponent/CardBaseAttack.png");
			case CardType.Utility: return GD.Load<Texture2D>("res://Sprites/CardSprites/CardBaseComponent/CardBaseUtility.png");
			case CardType.Special: return GD.Load<Texture2D>("res://Sprites/CardSprites/CardBaseComponent/CardBaseSpecial.png");
			default: return null; // maybe replace with error texture
		};
	}
}

public enum CardType // CardType list
{
	None,
	Attack,
	Utility,
	Special
}
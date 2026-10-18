using Godot;
using System;

public partial class CardVisuals : Node2D
{
	[Export] public CardStatResource CardData { get; set; }
	public override void _Ready()
	{
		UpdateCardValue(); // Obtains resource data
		UpdateCardGraphics();
	}
	public void UpdateCardValue() 
	{
		if (CardData == null) return;

		GetNode<Label>("CardName/NameLabel").Text = CardData.CardName;
		GetNode<Label>("CardDescription").Text = CardData.CardDescription;
		GetNode<Label>("CostDisplay/CostLabel").Text = CardData.CardCost.ToString();
	}
	public void UpdateCardGraphics()
	{
		if (CardData == null) return;

		// May rework to use sprite comp 

		GetNode<Sprite2D>("BaseCard/BaseCardComponent").Texture = CardData.TypeBaseTexture(); //reference card type
		
		// GetNode<Sprite2D>("CostDisplay/CostBaseComponent").Texture = CardData.; // path to costbasecomp sprite
		GetNode<Sprite2D>("CardPortrait/CardPortraitComponent").Texture = CardData.CardImage;
		
	}
}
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

		// WIP Base Sprite Logic
		// WIP Cost Base Sprite Logic
		GetNode<Sprite2D>("CardPortrait/CardPortraitSprite").Texture = CardData.CardImage;
		
	}
}

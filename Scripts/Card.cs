using Godot;
using System;

public partial class Card : Node2D
{
	private CardResource _cardData;
	[Export] public CardResource CardData
	{
		get => _cardData;
		set => _cardData = value;
	}
	public override void _Ready()
	{
		SetCardValue();
		UpdateCardGraphics();
	}
	private void SetCardValue()
	{
		if (_cardData == null) return;

		GetNode<Label>("CardName/NameLabel").Text = _cardData.CardName;
		GetNode<Label>("CardDescription").Text = _cardData.CardDescription;
		GetNode<Label>("CostDisplay/CostLabel").Text = _cardData.CardCost.ToString();
	}
	private void UpdateCardGraphics()
	{
		if (_cardData == null) return;

		// WIP Base Sprite Logic
		// WIP Cost Base Sprite Logic
		GetNode<Sprite2D>("CardImage/CardImageSprite").Texture = _cardData.CardImage;
		
	}
}

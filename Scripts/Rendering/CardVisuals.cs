using Godot;
using System;

public partial class CardVisuals : Node2D
{
	public CardStatResource CardData;
	public Card Card;
	public override void _Ready()
	{
		UpdateCardValue(); // Obtains resource data
		UpdateCardGraphics();
	}

	public void UpdateCardValue() 
	{
		if (CardData == null) return;

		GetNode<Label>("CardName/NameLabel").Text = CardData.CardName;
		GetNode<Label>("CardDescription/DescriptionLabel").Text = CardData.CardDescription;
		GetNode<Label>("CostDisplay/CostLabel").Text = CardData.CardCost.ToString();
		GetNode<Label>("CardType/CardTypeLabel").Text = CardData.CardType.ToString();
	}
	public void UpdateCardGraphics()
	{
		if (CardData == null) return;

		GetNode<Sprite2D>("CardType/BaseCard/BaseCardComponent").Texture = CardData.TypeBaseTexture(); //reference card type
		GetNode<Sprite2D>("CardPortrait/CardPortraitComponent").Texture = CardData.CardPortrait;
	}
	public void _on_area_2d_input_event(Node viewport, InputEvent @event, int shape_idx)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			CardSystem cardSystem = GetParent<CardSystem>();
			cardSystem.CardManager.Play(Card, cardSystem);
		}
	}
}
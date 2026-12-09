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
    public void Highlight()
    {
		GetNode<Sprite2D>("CardFrame/CardFrameComponent").Modulate = new Color(1, 1, 0); // Yellow highlight
	}
    public void UnHighlight()
    {
		GetNode<Sprite2D>("CardFrame/CardFrameComponent").Modulate = new Color(1, 1, 1); // 
	}
}
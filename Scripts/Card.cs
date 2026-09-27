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
		UpdateCardGraphics();
	}
	private void UpdateCardGraphics()
    {
        if (_cardData == null) return;

		// WIP Base Sprite Logic
        GetNode<Label>("CardName/NameLabel").Text = _cardData.CardName;
        GetNode<Label>("CardName/CardDescription").Text = _cardData.CardDescription;
		// WIP Cost Base Sprite Logic
        GetNode<Label>("CostDisplay/CostLabel").Text = _cardData.CardCost.ToString();
		//GetNode<Texture2D>("CardName/CardImage").Image = _cardData.CardImage;
        
    }
}
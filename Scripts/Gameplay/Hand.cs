using Godot;
using System.Collections.Generic;

public partial class Hand : Container
{
	[Export] public PackedScene CardVisualsScene { get; set; }

	[Export] public Curve HandCurve { get; set; }
	[Export] public Curve RotationCurve { get; set; }

	[Export] public int MaxRotationDegrees { get; set; } = 5;
	[Export] public int XSeperation { get; set; } = 120;
	[Export] public int YMinimum { get; set; } = 0;
	[Export] public int YMaximum { get; set; } = 15;

	private readonly List<CardVisuals> cards = new();
	private CardSystem cardSystem;

	public override void _Ready()
	{
		// Hand's parent is the Node2D named "Hand";
		// its parent is the CardSystem node.
		cardSystem = GetNode<CardSystem>("../..");
	}

	public void DrawCards(int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			CardStatResource cardData = cardSystem.DrawCard();

			// The deck is empty.
			if (cardData == null)
				break;

			if (CardVisualsScene == null)
			{
				GD.PushError("Assign CardVisualsScene on the Hand node.");
				return;
			}

			CardVisuals card = CardVisualsScene.Instantiate<CardVisuals>();

			// Set data before AddChild: adding it to the scene triggers _Ready().
			card.CardData = cardData;
			AddChild(card);
			cards.Add(card);
		}

		LayoutCards();
	}

	private void LayoutCards()
	{
		if (cards.Count == 0)
			return;

		float middleIndex = (cards.Count - 1) / 2.0f;

		for (int i = 0; i < cards.Count; i++)
		{
			float x = (i - middleIndex) * XSeperation;
			cards[i].Position = new Vector2(x, 0);
		}
	}
}

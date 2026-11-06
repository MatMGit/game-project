using Godot;
using System.Collections.Generic;

public partial class CardSystem : Node2D
{
	// Add card resources in the Inspector. Repeat a resource to include duplicates.
	[Export]
	public Godot.Collections.Array<CardStatResource> StartingDeck { get; set; } = new();

	private readonly List<CardStatResource> deck = new();
	private readonly RandomNumberGenerator random = new();
	private Hand hand;

	public override void _Ready()
	{
		// In CardSystem.tscn, Hand is nested at Hand/Hand.
		hand = GetNode<Hand>("Hand/Hand");

		foreach (CardStatResource card in StartingDeck)
		{
			if (card != null)
				deck.Add(card);
		}

		ShuffleDeck();

		// Test with 5 cards
		hand.DrawCards(5);
	}

	public CardStatResource DrawCard()
	{
		if (deck.Count == 0)
			return null;

		CardStatResource card = deck[0];
		deck.RemoveAt(0);
		return card;
	}

	private void ShuffleDeck()
	{
		random.Randomize();

		for (int i = deck.Count - 1; i > 0; i--)
		{
			int j = random.RandiRange(0, i);
			(deck[i], deck[j]) = (deck[j], deck[i]);
		}
	}
}

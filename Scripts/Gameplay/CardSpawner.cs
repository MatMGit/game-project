using Godot;
using System;

public partial class CardSpawner
{
	private PackedScene CardVisualsScene;
	private static int OffsetX = 0;
	private static int OffsetY = 0;
	public CardSpawner(PackedScene CardVisualsScene) // Constructor to initialize the PackedScene
	{
		this.CardVisualsScene = CardVisualsScene;
	}
	public void SpawnCard(CardStatResource cardData, Card card, CardSystem cardSystem)
	{
		CardVisuals newCard = CardVisualsScene.Instantiate<CardVisuals>();
		Offset(newCard); // Set Position so cards don't overlap
		newCard.CardData = cardData; // Set CardData so _Ready() goes before AddChild
		newCard.Card = card; // Set Card so _Ready() goes before AddChild
		cardSystem.AddChild(newCard); // Add scene tree
	}
	public void Offset(CardVisuals newCard)
	{
		newCard.Position += new Vector2(OffsetX, OffsetY);
		OffsetX += 250; // Increment offset for next card
	}
}
using Godot;
using System;

public partial class SpawnCards : Node2D
{
	[Export] private PackedScene CardVisualsScene;
	private static int OffsetX = 0;
	private static int OffsetY = 0;
	public override void _Ready()
	{
		AddToGroup("CardSpawner"); // Adds to Spawner Group for CardButton
	}

	public void SpawnCard(CardStatResource cardData)
	{
		CardVisuals newCard = CardVisualsScene.Instantiate<CardVisuals>();
		newCard.Position = Position + new Vector2(OffsetX, OffsetY); // Set Position so cards don't overlap
		OffsetX += 0; // Increment offset for next card
		newCard.CardData = cardData; // Set CardData so _Ready() goes before AddChild
		AddChild(newCard); // Add scene tree
	}
}
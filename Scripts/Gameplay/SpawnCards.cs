using Godot;
using System;

public partial class SpawnCards : Node2D
{
	[Export] private PackedScene CardVisualsScene;

	public override void _Ready()
	{
		AddToGroup("CardSpawner"); // Adds to Spawner Group for CardButton
	}

	public void SpawnCard(CardStatResource cardData)
	{
		CardVisuals newCard = CardVisualsScene.Instantiate<CardVisuals>(); 
		newCard.CardData = cardData; // Set CardData so _Ready() goes before AddChild 
		AddChild(newCard); // Add scene tree
	}
}
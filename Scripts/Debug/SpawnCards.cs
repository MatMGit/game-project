using Godot;
using System;

public partial class SpawnCards : Node2D
{
	[Export] private PackedScene CardVisualsScene;

	public void SpawnCard(CardStatResource cardData)
	{
		CardVisuals newCard = CardVisualsScene.Instantiate<CardVisuals>(); 
		newCard.CardData = cardData; // Set CardData so _Ready() goes before AddChild 
		AddChild(newCard); // Add scene tree
	}
}

using Godot;
using System;

public partial class SpawnCards : Node2D
{
	[Export] private PackedScene CardVisualsScene;

	public void SpawnCard(CardStatResource data)
	{

		CardVisuals NewCard = CardVisualsScene.Instantiate<CardVisuals>();
		NewCard.CardData = data; //Set CardData so _Ready() goes before AddChild 
		
		AddChild(NewCard);
	}
}

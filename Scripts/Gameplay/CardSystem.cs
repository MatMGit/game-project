using Godot;
using System;

public partial class CardSystem : Node2D
{
	[Export] public InventoryScriptResource Inventory { get; set; }
	public CardManager CardManager;
	public override void _Ready()
	{
		CardManager = new CardManager();
		BeginGame();
	}
	public void BeginGame()
	{
		foreach (CardStatResource cardData in Inventory.Inventory)
		{
			Card card = new Card(cardData);
			CardManager.AddTopDeck(card);
			SpawnCards spawner = GetTree().GetFirstNodeInGroup("CardSpawner") as SpawnCards; // Finds Spawner Group
			spawner.SpawnCard(cardData);
		}
	}

	//List<Card> Inventory = new List<Card>() { Attack, Attack, Block};
}
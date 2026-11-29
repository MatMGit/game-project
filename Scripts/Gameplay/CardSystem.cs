using Godot;
using System;

public partial class CardSystem : Node2D
{
	[Export] public InventoryScriptResource Inventory { get; set; }
	[Export] private PackedScene CardVisualsScene { get; set; }
	public CardManager CardManager;
	private CardSpawner CardSpawner;
	public override void _Ready()
	{
		CardManager = new CardManager();
		CardSpawner = new CardSpawner(CardVisualsScene); // Initialize the CardSpawner with the PackedScene
		BeginGame();
	}
	public void BeginGame()
	{
		foreach (CardStatResource cardData in Inventory.Inventory)
		{
			Card card = new Card(cardData);
			CardManager.AddTopDeck(card);
			CardSpawner.SpawnCard(cardData, card, this);
		}
		CardManager.ShuffleDeck();
		CardManager.Draw(2);
	}
}
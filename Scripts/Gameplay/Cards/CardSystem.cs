using Godot;
using System;

public partial class CardSystem : Node2D
{
	[Export] public InventoryScriptResource Inventory { get; set; }
	[Export] private PackedScene CardVisualsScene { get; set; }
	public CardManager CardManager;
	public CombatSystem CombatSystem;
	public override void _Ready()
	{
		CardManager = new CardManager();
		Renderer.GetInstance().init(CardVisualsScene, this);
		BeginGame();
	}
	public void BeginGame()
	{
		foreach (CardStatResource cardData in Inventory.Inventory)
		{
			Card card = new Card(cardData);
			CardManager.AddTopDeck(card);
		}
		CardManager.ShuffleDeck();
		CardManager.Draw(4);
	}
}
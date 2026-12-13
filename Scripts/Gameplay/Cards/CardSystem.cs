using Godot;
using System;

public partial class CardSystem : Node2D
{
	[Export] public CardInventoryScriptResource CardInventory { get; set; }
	[Export] private PackedScene CardVisualsScene { get; set; }
    [Export] private HandArea HandArea { get; set; }
	public CardManager CardManager;
    [Export] public EntitySystem EntitySystem { get; set; }
	public CombatSystem CombatSystem; // WIP Connect with Combat
	public override void _Ready()
	{
		CardManager = new();
        CombatSystem = new();
		CardRenderSystem.GetInstance().Init(CardVisualsScene, HandArea, this);
		BeginGame();
	}
	public void BeginGame()
	{
		foreach (CardStatResource cardData in CardInventory.CardInventory) 
		{
			Card card = new Card(cardData);
			CardManager.AddTopDeck(card);
		}
		CardManager.ShuffleDeck();
		CardManager.Draw(8);
	}
}
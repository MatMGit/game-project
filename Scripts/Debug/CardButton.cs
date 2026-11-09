using Godot;
using System;

public partial class CardButton : Button
{
	[Export] public CardStatResource CardData { get; set; } // Card
    
	public override void _Ready()
    {
        Pressed += OnButtonPressed; // Automatically connect the button's pressed signal
    }

	private void OnButtonPressed()
    {
        SpawnCards spawner = GetTree().GetFirstNodeInGroup("CardSpawner") as SpawnCards; // Finds Spawner Group
		spawner.SpawnCard(CardData);
    }
}

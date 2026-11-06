using Godot;
using System;

public partial class CardButton : Button
{
<<<<<<< Updated upstream
	[Export] public CardStatResource CardData { get; set; }

=======
	[Export] public CardStatResource CardData { get; set; } // Card
	
>>>>>>> Stashed changes
	public override void _Ready()
	{
		Pressed += OnButtonPressed; // Automatically connect the button's pressed signal
	}

	private void OnButtonPressed()
<<<<<<< Updated upstream
    {
        var Spawner = GetNode<SpawnCards>("/root/MainGame/Debug/DebugRoot/SpawnCards");
		Spawner.SpawnCard(CardData);
    }
=======
	{
		SpawnCards spawner = GetTree().GetFirstNodeInGroup("CardSpawner") as SpawnCards; // Finds Spawner Group
		spawner.SpawnCard(CardData);
	}
>>>>>>> Stashed changes
}

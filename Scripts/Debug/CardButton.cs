using Godot;
using System;

public partial class CardButton : Button
{
	[Export] public CardStatResource CardData { get; set; }

	public override void _Ready()
    {
        Pressed += OnButtonPressed; // Automatically connect the button's pressed signal
    }

	private void OnButtonPressed()
    {
        var Spawner = GetNode<SpawnCards>("/root/MainGame/Debug/DebugRoot/SpawnCards");
		Spawner.SpawnCard(CardData);
    }
}

using Godot;
using System;

public partial class CardSceneButton : Button
{
	public override void _Ready()
    {
        Pressed += OnButtonPressed; // Automatically connect the button's pressed signal
    }
	public override void OnButtonPressed()
	{
	}
}

/*
using Godot;
using System;

[Tool] public partial class CardSystem : Node2D
{
	[Export] public int HandRadius { get; set; } = 100;
	[Export] public float CardAngle { get; set; } = 90;

	// Debug
	[Export] private Node2D TestCard;
	public CollisionShape2D CollisionShape;

	public override void _Ready()
	{
		CollisionShape = GetNode<CollisionShape2D>("Hand/DebugShape");
		GetCardPosition(CardAngle);
	}

	public override void _Process(double delta)
	{
		// Debug
		if (CollisionShape.Shape is CircleShape2D circleShape) // Casts as CircleShape2D
        {
            if (circleShape.Radius != HandRadius)
            {
                circleShape.Radius = HandRadius;
            }
        }
		
		TestCard.Position = (GetCardPosition(CardAngle));
	}

	public Vector2 GetCardPosition(float angleDegree)
	{
		float angleRadians = Mathf.DegToRad(angleDegree);
		float x = HandRadius * Mathf.Cos(angleRadians);
		float y = HandRadius * Mathf.Sin(angleRadians);
		return new Vector2(x, y);
	}
}
*/
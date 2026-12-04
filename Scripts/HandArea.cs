using Godot;
using System;
using System.Collections.Generic;
public partial class HandArea : Area2D
{
    public void _on_input_event(Node viewport, InputEvent @event, int shape_idx)
    {
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            GD.Print("HandArea clicked");
            CardSystem cardSystem = GetParent<CardSystem>();
            List<Card> handCards = cardSystem.CardManager.GetHand();
            int cardHeight = CardRenderSystem.CardHeight; 
            int cardWidth = CardRenderSystem.CardWidth; 

            GD.Print(handCards.Count + " cards in hand");
            foreach (Card card in handCards)
            {
                CardVisuals cardVisual = CardRenderSystem.GetInstance().GetCardVisual(card); // Card position
                float cardX = cardVisual.Position.X - cardWidth / 2f;
                float cardY = cardVisual.Position.Y - cardHeight / 2f;

                Vector2 worldPos = GetCanvasTransform().AffineInverse() * mouseEvent.Position; // Convert mouse position to world coordinates

                if (worldPos.X >= cardX && worldPos.X <= cardX + cardWidth && worldPos.Y >= cardY && worldPos.Y <= cardY + cardHeight)
                {
                    cardSystem.CardManager.Play(card, cardSystem);
                    break; // Exit the loop after playing the card
                }
            }
        }
    }
}

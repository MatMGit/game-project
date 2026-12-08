using Godot;
using System;
using System.Collections.Generic;

public partial class HandArea : Area2D
{
    public void _on_input_event(Node viewport, InputEvent @event, int shape_idx) // Check Left Click
    {
        Card card = CheckCardHovered();
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left && card != null)
        {
            CardSystem cardSystem = GetParent<CardSystem>();
            cardSystem.CardManager.Play(card, cardSystem);
        }
    }

    public Card CheckCardHovered() // Returns card under mouse position, or null if none
    {
        CardSystem cardSystem = GetParent<CardSystem>();
        List<Card> handCards = cardSystem.CardManager.GetHand();
        int cardHeight = CardRenderSystem.CardHeight;
        int cardWidth = CardRenderSystem.CardWidth;

        foreach (Card card in handCards)
        {
            CardVisuals cardVisual = CardRenderSystem.GetInstance().GetCardVisual(card); // Card position
            float cardX = cardVisual.Position.X - cardWidth / 2f;
            float cardY = cardVisual.Position.Y - cardHeight / 2f;

            Vector2 worldPos = GetCanvasTransform().AffineInverse() * GetViewport().GetMousePosition(); // Convert mouse position to world coordinates

            if (worldPos.X >= cardX && worldPos.X <= cardX + cardWidth && worldPos.Y >= cardY && worldPos.Y <= cardY + cardHeight) // Check if mouse on a card
            {
                return card; // Return the card if the mouse is on it
            }
        }
        return null; // Return null if no card is found under the mouse position
    }
    public override void _Process(double delta)
    {
        Card hoveredCard = CheckCardHovered();
        CardSystem cardSystem = GetParent<CardSystem>();
        List<Card> handCards = cardSystem.CardManager.GetHand();
        foreach (Card card in handCards)
        {
            CardVisuals cardVisual = CardRenderSystem.GetInstance().GetCardVisual(card);
            if (cardVisual == null) continue; // Skip if cardVisual is null

            if (card == hoveredCard)
            {
                cardVisual.Highlight();
            }
            else 
            {
                cardVisual.UnHighlight();
            }
        }
    }
}
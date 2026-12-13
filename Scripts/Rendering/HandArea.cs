using Godot;
using System;
using System.Collections.Generic;

public partial class HandArea : Area2D
{
    private Card LastHoveredCard = null;
    public void _on_input_event(Node viewport, InputEvent @event, int shape_idx) // Check Left Click
    {
        Card card = CheckCardHovered();
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left && card != null)
        {
            CardSystem cardSystem = GetParent<CardSystem>();
            cardSystem.CombatSystem.Move(cardSystem, card);
        }
    }

    public Card CheckCardHovered() // Returns card under mouse position, or null if none
    {
        CardSystem cardSystem = GetParent<CardSystem>();
        List<Card> handCards = cardSystem.CardManager.GetHand();
        int cardHeight = CardRenderSystem.CardHeight;
        int cardWidth = CardRenderSystem.CardWidth;

        if (handCards.Contains(LastHoveredCard))
        {
            // Move the last hovered card to the front of the list to prioritize it in the check
            handCards.Remove(LastHoveredCard);
            handCards.Insert(0, LastHoveredCard);
        }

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


        for (int i = 0; i < handCards.Count; i++)
        {
            Card card = handCards[i];
            CardVisuals cardVisual = CardRenderSystem.GetInstance().GetCardVisual(card); // Card visual for the card
            if (cardVisual == null) continue; // Skip if cardVisual is null

            if (hoveredCard == null)
            {
                cardVisual.ZIndex = 0; // Reset zIndex if no card is hovered
            }
            else // if (hoveredCard != null)
            { // Add this to default updatehandrender later
                int zIndex = -Math.Abs(i - handCards.IndexOf(hoveredCard)); // Calculate zIndex based on distance from hovered card
                cardVisual.ZIndex = zIndex; // Set zIndex to negative value for proper layering
            } 


            if (card == hoveredCard)
            {
                cardVisual.Highlight();
            }
            else 
            {
                cardVisual.UnHighlight();
            }
        }
        LastHoveredCard = hoveredCard; // temp variable to store last hovered card, so it can be prioritized in the next check
    }
}
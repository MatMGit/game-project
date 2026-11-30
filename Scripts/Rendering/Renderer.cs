using Godot;
using System;
using System.Collections.Generic;
public partial class Renderer
{
    List<CardVisuals> HandList = new List<CardVisuals>();
    private Dictionary<Card, CardVisuals> Visuals = new();
    private PackedScene CardVisualsScene;
    private CardSystem CardSystem;

    public void init(PackedScene scene, CardSystem cardSystem)
    {
        CardVisualsScene = scene;
        CardSystem = cardSystem;
    }
    public void AddCard(Card card)
    {
        if (!Visuals.ContainsKey(card))
        {
            SpawnCard(card);
        }
    }
    public void RemoveCard(Card card)
    {
        if (Visuals.ContainsKey(card))
        {
            CardVisuals cardVisual = Visuals[card];
            Visuals.Remove(card);
            cardVisual.QueueFree();
        }
    }

    public void UpdateHandDisplay() // Updates card display with list from CardManager
    {
        List<Card> hand = CardSystem.CardManager.GetHand();

        for (int i = HandList.Count - 1; i >= 0; i--) // backwards loop to avoid concurrent modification
        {
            CardVisuals card = HandList[i];
            if (!hand.Contains(card.Card)) // If card is not in hand, remove it
            {
                HandList.Remove(Visuals[card.Card]);
                RemoveCard(card.Card);
            }
        }

        for (int i = 0; i < hand.Count; i++) // Adds to hand // WIP positioning
        {
            AddCard(hand[i]); // Ensure the card visuals are created
            Card card = hand[i];
            PositionHandCard(card, i, hand.Count);
            if (!HandList.Contains(Visuals[card]))
            {
                HandList.Add(Visuals[card]);
            }
        }
    }
    public void PositionHandCard(Card card, int index, int HandCount) // Adjust the spacing as needed
    {
        int CardWidth = 240;
        int Gap = 10;
        int HandWidth = 1120;
        HandWidth = Math.Min(HandWidth, (Gap + CardWidth) * HandCount);
        int CardSpacing = HandWidth / HandCount;
        Vector2 HandPosition = new Vector2(CardSpacing * index + CardSpacing / 2 - HandWidth / 2, 0);
        
        CardVisuals Visual = Visuals[card];
        Visual.Position = HandPosition;
    }


    public void SpawnCard(Card card) // Spawn spawn card nodes trees
    {
        CardVisuals newCard = CardVisualsScene.Instantiate<CardVisuals>();
        newCard.CardData = card.CardData; // Set CardData so _Ready() goes before AddChild
        newCard.Card = card; // Set Card so _Ready() goes before AddChild
        CardSystem.AddChild(newCard); // Add scene tree
        Visuals[card] = newCard; // Add to dictionary
    }

    private static readonly Renderer Instance = new Renderer();
    public static Renderer GetInstance()
    {
        return Instance;
    }
    private Renderer()
    {

    }
}


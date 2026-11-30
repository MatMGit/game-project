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
        if (!Visuals.ContainsKey(card))
        {
            CardVisuals cardVisual = Visuals[card];
            Visuals.Remove(card);
            cardVisual.QueueFree();
        }
    }
    public void UpdateHandDisplay()
    {
        int XOffSet = 250; // Adjust the spacing as needed
        int YOffSet = 0;
        List<Card> hand = CardSystem.CardManager.GetHand();

        foreach (CardVisuals cardVisual in HandList) // Compare hand, get old stuff out of hand
        {
            cardVisual.Position += new Vector2(0, 50); // Move card - RemoveCard
            if (!hand.Contains(cardVisual.Card)) // If card is not in hand, remove it
            {
                HandList.Remove(cardVisual);
            }
        }

        for (int i = 0; i < hand.Count; i++) // Adds to hand // WIP positioning
        {
            AddCard(hand[i]); // Ensure the card visuals are created
            Card card = hand[i];
            Visuals[card].Position = new Vector2(i * XOffSet, YOffSet); // Adjust the spacing as needed
            if (!HandList.Contains(Visuals[card]))
            {
                HandList.Add(Visuals[card]);
            }
        }
    }
    
    public void SpawnCard(Card card) // Spawn card in hand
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


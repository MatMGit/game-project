using Godot;
using System;
using System.Collections.Generic;
public class CardRenderSystem
{
    List<CardVisuals> _handList = new List<CardVisuals>();
    private Dictionary<Card, CardVisuals> _visuals = new();
    private PackedScene _cardVisualsScene;
    private CardSystem _cardSystem;
    private HandArea _handArea;
    public static readonly int CardWidth = 240; 
    public static readonly int CardHeight = 336;
    public static int HandWidth = 1120;
    private int _handY = 140;
    
     
    public void Init(PackedScene cardVisualsScene, HandArea handArea, CardSystem cardSystem)
    {
        _cardVisualsScene = cardVisualsScene;
        _cardSystem = cardSystem;
        
        // Set hand area and collision shape size and position
        _handArea = handArea;
        CollisionShape2D handCollisionShape = _handArea.GetNode<CollisionShape2D>("CollisionShape2D");
        RectangleShape2D handShape = handCollisionShape.Shape as RectangleShape2D;
        handCollisionShape.Position = new Vector2(0, _handY);
        handShape!.Size = new Vector2(HandWidth, CardHeight);
    }
    public CardVisuals GetCardVisual(Card card)
    {
        if (_visuals.ContainsKey(card))
        {
            return _visuals[card];
        }
        return null;
    }

    public void AddCard(Card card)
    {
        if (!_visuals.ContainsKey(card))
        {
            SpawnCard(card);
        }
    }
    public void RemoveCard(Card card)
    {
        if (_visuals.ContainsKey(card))
        {
            CardVisuals cardVisual = _visuals[card];
            _visuals.Remove(card);
            cardVisual.QueueFree();
        }
    }

    public void UpdateHandDisplay() // Updates card display with list from CardManager
    {
        List<Card> hand = _cardSystem.CardManager.GetHand();

        for (int i = _handList.Count - 1; i >= 0; i--) // backwards loop to avoid concurrent modification
        {
            CardVisuals card = _handList[i];
            if (!hand.Contains(card.Card)) // If card is not in hand, remove it
            {
                _handList.Remove(_visuals[card.Card]);
                RemoveCard(card.Card);
            }
        }

        for (int i = 0; i < hand.Count; i++) // Adds to hand // WIP positioning
        {
            AddCard(hand[i]); // Ensure the card visuals are created
            Card card = hand[i];
            PositionHandCard(card, i, hand.Count);
            if (!_handList.Contains(_visuals[card]))
            {
                _handList.Add(_visuals[card]);
            }
        }
    }
    public void PositionHandCard(Card card, int index, int handCount) // Adjust the spacing as needed
    {
        int gap = 10;
        HandWidth = Math.Min(HandWidth, (gap + CardWidth) * handCount);
        int cardSpacing = HandWidth / handCount;
        Vector2 handPosition = new Vector2(cardSpacing * index + cardSpacing / 2f - HandWidth / 2f, _handY);
            
        CardVisuals visual = _visuals[card];
        visual.Position = handPosition;
    }


    public void SpawnCard(Card card) // Spawn spawn card nodes trees
    {
        CardVisuals newCard = _cardVisualsScene.Instantiate<CardVisuals>();
        newCard.CardData = card.CardData; // Set CardData so _Ready() goes before AddChild
        newCard.Card = card; // Set Card so _Ready() goes before AddChild
        _cardSystem.AddChild(newCard); // Add scene tree
        _visuals[card] = newCard; // Add to dictionary
    }
    private static readonly CardRenderSystem Instance = new CardRenderSystem();
    public static CardRenderSystem GetInstance()
    {
        return Instance;
    }
    private CardRenderSystem()
    {
        
    }
}
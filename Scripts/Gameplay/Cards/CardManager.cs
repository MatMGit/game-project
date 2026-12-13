using Godot;
using System;
using System.Collections.Generic;

public class CardManager
{
	private List<Card> _drawPile = new List<Card>(); 
	private List<Card> _handPile = new List<Card>();
	private List<Card> _discardPile = new List<Card>();
	public void AddTopDeck(Card card) // Add to top of deck
	{
		_drawPile.Insert(0, card);
	}
	public void ShuffleDeck() // Fisher-Yate's shuffle
	{
		for (int i = _drawPile.Count - 1; i > 0; i--)
		{
			int j = Random.Shared.Next(i + 1);
			(_drawPile[i], _drawPile[j]) = (_drawPile[j], _drawPile[i]);
		}
	}
	public void Draw(int x) // Deck to hand
	{
		for (int i = 0; i < x; i++)
		{
			if (_drawPile.Count > 0) // Check if deck is has cards 
			{
				_handPile.Insert(0, _drawPile[0]);
				_drawPile.RemoveAt(0);
				CardRenderSystem.GetInstance().AddCard(_handPile[0]);
			}
		}
		CardRenderSystem.GetInstance().UpdateHandDisplay();
	}
	public void Play(Card card, CardSystem cardSystem) // Hand to Discard + CardScript, exposes cardSystem to apply effects in game
	{
		if (!_handPile.Contains(card)) // Check if in hand
		{
			GD.Print("Card not in hand"); // something
			return;
		}
		foreach (var script in card.CardData.CardScriptResource) // Scripts of card
		{
			script.Action(card, cardSystem);
		}    
		Discard(card);
	}
	public void Discard(Card card) // Hand to Discard
	{
		_discardPile.Insert(0, _handPile[0]);
		_handPile.Remove(card);
		CardRenderSystem.GetInstance().UpdateHandDisplay();
	}
	public List<Card> GetHand() // Copies hand for external use, prevents direct manipulation of hand
	{
		return new List<Card>(_handPile);
	}
}


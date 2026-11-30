using Godot;
using System;
using System.Collections.Generic;

public partial class CardManager
{
	List<Card> DrawPile = new List<Card>();
	List<Card> HandPile = new List<Card>();
	List<Card> DiscardPile = new List<Card>();

	public void AddTopDeck(Card card) // Add to top of deck
	{
		DrawPile.Insert(0, card);
	}
	public void ShuffleDeck() // Fisher-Yate's shuffle
	{
		for (int i = DrawPile.Count - 1; i > 0; i--)
		{
			int j = Random.Shared.Next(i + 1);
			(DrawPile[i], DrawPile[j]) = (DrawPile[j], DrawPile[i]);
		}
	}
	public void Draw(int x) // Deck to hand
	{
		for (int i = 0; i < x; i++)
		{
			if (DrawPile.Count > 0) // Check if deck is has cards 
			{
				HandPile.Insert(0, DrawPile[0]);
				DrawPile.RemoveAt(0);
				Renderer.GetInstance().AddCard(HandPile[0]);
			}
		}
		Renderer.GetInstance().UpdateHandDisplay();
	}
	public void Play(Card card, CardSystem cardSystem) // Hand to Discard + CardScript, exposes cardSystem to apply effects in game
	{
		if (!HandPile.Contains(card)) // Check if in hand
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
		DiscardPile.Insert(0, DrawPile[0]);
		HandPile.Remove(card);
		Renderer.GetInstance().UpdateHandDisplay();

	}
	public List<Card> GetHand() // Copies hand for external use, prevents direct manipulation of hand
	{
		return new List<Card>(HandPile);
	}
}


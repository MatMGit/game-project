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
			}
		}
	}
	public void Play(int x)
	{
		// Hand to Discard + CardScript
	}
	public void Discard(int x)
	{
		// Hand to Discard
	}
}


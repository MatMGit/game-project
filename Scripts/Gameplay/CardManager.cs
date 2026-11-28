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
	public void Shuffle(int x)
	{

		// Randomize deck
	}
	public void Draw(int x)
	{

		// Deck to hand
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


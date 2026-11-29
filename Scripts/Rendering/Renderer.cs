using Godot;
using System;
using System.Collections.Generic;

public partial class Renderer
{
    private Dictionary<Card, CardVisuals> Visuals = new();
    public void AddCard(Card card, CardVisuals cardVisuals)
    {
        Visuals[card] = cardVisuals;
    }
    public void RemoveCard(Card card)
    {
        Visuals.Remove(card);
    }
    public void UpdateHandDisplay()
    {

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


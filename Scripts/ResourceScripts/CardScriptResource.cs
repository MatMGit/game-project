using Godot;
using System;

[GlobalClass] public abstract partial class CardScriptResource : Resource
{
    public abstract void Action(Card card, CardSystem cardSystem);
}

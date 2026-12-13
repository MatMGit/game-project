using Godot;
using System;

public partial class OneInN : TurnEntityCounter
{
	private readonly int TimeBeforeAction;
    public OneInN(int timeBeforeAction)
    {
	    this.TimeBeforeAction = timeBeforeAction;
    }
	public override int TurnCount(CombatSystem combatSystem, Card card, Entity entity)
	{
		int turnCost = card.CardData.CardCost;
        int turnTime = combatSystem.TurnTime;
        int previousMoves = turnTime / TimeBeforeAction;
        int currentMoves = (turnTime + turnCost) / TimeBeforeAction;
		return currentMoves - previousMoves;
	}

}

using Godot;
using System;
using System.Collections.Generic;
public partial class CombatSystem
{
    public int TurnTime;
    public void Move(CardSystem cardSystem, Card card)
	{
        List<Entity> entities = cardSystem.EntitySystem.GetEntities();
        
        foreach (Entity entity in entities)
		{
            if (entity._team == Team.Enemy)
            {
	            int moves = entity.TurnEntityCounter.TurnCount(this, card, entity);
                for (int i = 0; i < moves; i++) // does that many times
                {
	                foreach (EntityScriptResource entityScript in entity.EntityData.EntityScriptResource)
					{
                        entityScript.Action(entity, cardSystem);
	                }
                }
                GD.Print("Time " + TurnTime + " Moves " + moves);
            }
        }
		cardSystem.CardManager.Play(card, cardSystem);
        TurnTime += card.CardData.CardCost;
	}
	public void HurtTarget(Entity target, int damage)
	{
		target.Hurt(damage);
	}
}

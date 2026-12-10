using UnityEngine;
using System.Collections.Generic;

public abstract class BotBrain
{
    //playerAttackRate[slot] = how often the player attacked in that slot in past turns (0 to 1)
    public abstract Card[] ChooseCards(List<Card> hand, int energy, int slotCount, float[] playerAttackRate);

    // finds an affordable card of the given type, removes it from "available"
    // and subtracts its cost from "energy"
    protected Card TakeCard(List<Card> available, CardType type, ref int energy)
    {
        for (int i = 0; i < available.Count; i++)
        {
            Card c = available[i];
            if (c.Type == type && c.Cost <= energy)
            {
                available.RemoveAt(i);
                energy -= c.Cost;
                return c;
            }
        }
        return null; // no card of that type available or not enough energy
    }    
}

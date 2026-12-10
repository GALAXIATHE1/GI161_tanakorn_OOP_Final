using UnityEngine;
using System.Collections.Generic;

public class RandomBrain : BotBrain
{
    public override Card[] ChooseCards(List<Card> hand, int energy, int slotCount, float[] playerAttackRate)
    {
        Card[] plan = new Card[slotCount];
        List<Card> available = new List<Card>(hand);

        for (int slot = 0; slot < slotCount; slot++)
        {
            if (available.Count == 0) break;
            if (Random.value > 0.6f) continue;

            Card card = available[Random.Range(0, available.Count)];
            if (card.Cost <= energy)
            {
                plan[slot] = card;
                energy -= card.Cost;
                available.Remove(card);
            }
        }
        return plan;
    }
}

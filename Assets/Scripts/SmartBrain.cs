using UnityEngine;
using System.Collections.Generic;

public class SmartBrain : BotBrain
{
    public override Card[] ChooseCards(List<Card> hand, int energy, int slotCount, float[] playerAttackRate)
    {
        Card[] plan = new Card[slotCount];
        List<Card> available = new List<Card>(hand);

        // sometimes try to play a Charge + Attack combo
        if (Random.value < 0.5f)
        {
            Card charge = TakeCard(available, CardType.Charge, ref energy);
            if (charge != null)
            {
                Card attack = TakeCard(available, CardType.Attack, ref energy);
                if (attack != null)
                {
                    int chargeSlot = Random.Range(0, slotCount - 1);
                    plan[chargeSlot] = charge;
                    plan[chargeSlot + 1] = attack;
                }
                else
                {
                    available.Add(charge); // put it back if we can't use it
                    energy += charge.Cost;
                }
            }
        }

        //fill the remaining slots with player's behavior in mind
        for (int slot = 0; slot < slotCount; slot++)
        {
            if (plan[slot] != null) continue;

            Card pick = null;
            if (playerAttackRate[slot] >= 0.5f)
            {
                //try to parry/block the player's attack
                pick = TakeCard(available, CardType.Parry, ref energy);
                if (pick == null) pick = TakeCard(available, CardType.Block, ref energy);
            }
            else if (Random.value < 0.7f)
            {
                pick = TakeCard(available, CardType.Attack, ref energy);
            }
            plan[slot] = pick; // may be null if no card is available or affordable
        }
        return plan;
    }
}

using UnityEngine;

public class CardTest : MonoBehaviour
{
    void Start()
    {
        Character p = new Character("Player", 10, 6, 4);
        Character b = new Character("Bot", 10, 6, 4);
        Timeline t = new Timeline();

        t.SetPlayerCard(0, new ChargeCard());
        t.SetPlayerCard(2, new AttackCard());

        t.SetBotCard(0, new BlockCard());

        for (int i = 0; i < Timeline.SlotCount; i++)
        {
            BattleResult r = t.ResolveSlot(i, p, b);
            Debug.Log("Slot " + i + " -> Bot Hp: " + b.Hp + ", result: " + r);
        }
        //Expected Bot's Hp : 10, 10, 6, 6 (got hit for 4 dmg from Charged Attack)

        //Draw from trading damage TEST
        Character p2 = new Character("P2", 10, 6, 4);
        Character b2 = new Character("B2", 10, 6, 4);
        p2.TakeDamage(9);
        b2.TakeDamage(9);
        Timeline t2 = new Timeline();
        t2.SetPlayerCard(0, new AttackCard());
        t2.SetBotCard(0, new AttackCard());
        Debug.Log("Double KO -> " + t2.ResolveSlot(0, p2, b2) + " (expected Draw)");
    }
}
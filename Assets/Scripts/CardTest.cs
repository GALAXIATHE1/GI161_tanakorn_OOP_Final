using UnityEngine;

public class CardTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Character p = new Character("Player", 10, 6, 4);
        Character b = new Character("Bot", 10, 6, 4);

        new BlockCard().Resolve(new AttackCard(), p, b);
        Debug.Log("Block vs Attack -> Player Energy: " + p.Energy + " (expected 5)");

        new ParryCard().Resolve(new AttackCard(), p, b);
        Debug.Log("Parry vs Attack -> Bot Hp: " + b.Hp + " (expected 8)");

        new ChargeCard().Resolve(null, p, b);
        Debug.Log("Charge alone -> bonus: " + p.ChargeBuff + " (expected 2)");

        new AttackCard().Resolve(null, p, b);
        Debug.Log("Charged Attack vs nothing -> Bot Hp: " + b.Hp + " (expected 4)");

        new ChargeCard().Resolve(new AttackCard(), p, b);
        Debug.Log("Charge vs Attack -> bonus: " + p.ChargeBuff + " (expected 0)");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

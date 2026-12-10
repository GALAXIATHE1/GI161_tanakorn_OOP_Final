using UnityEngine;

public class AttackCard : Card
{
    public AttackCard()
    {
        Name = "Attack";
        Cost = 1;
        Type = CardType.Attack;
    }

    public override void Resolve(Card opponentCard, Character owner, Character opponent)
    {
        int bonus = owner.ConsumeChargeBuff();
        int damage = 0;
        //Deal 2 damage
        if (opponentCard == null)
        {
            damage = 2;
        }
        //Deal 1 damage if opponent play "Attack"
        else if (opponentCard.Type == CardType.Attack)
        {
            damage = 1;
        }
        //Deal 2 dmg too. "Charge" is a defenseless move
        else if (opponentCard.Type == CardType.Charge)
        {
            damage = 2;
        }

        //buff from "Charge" only boost damaging actions
        if (damage > 0)
        {
            opponent.TakeDamage(damage + bonus);
        }
    }
}

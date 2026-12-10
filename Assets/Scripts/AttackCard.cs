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
        
        if (opponentCard == null)
        {
            damage = 2;
        }
        else if (opponentCard.Type == CardType.Attack)
        {
            damage = 1;
        }
        else if (opponentCard.Type == CardType.Charge)
        {
            damage = 2;
        }

        if (damage > 0)
        {
            opponent.TakeDamage(damage + bonus);
        }
    }
}

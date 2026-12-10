using UnityEngine;

public class ParryCard : Card
{
    public ParryCard()
    {
        Name = "Parry";
        Cost = 2;
        Type = CardType.Parry;
    }

    public override void Resolve(Card opponentCard, Character owner, Character opponent)
    {
        int bonus = owner.ConsumeChargeBuff();

        //Counter "Attack"
        if (opponentCard != null && opponentCard.Type == CardType.Attack)
        {
            opponent.TakeDamage(2 + bonus);
        }
    }
}

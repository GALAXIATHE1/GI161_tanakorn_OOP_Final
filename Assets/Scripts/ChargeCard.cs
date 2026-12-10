using UnityEngine;

public class ChargeCard : Card
{
    public ChargeCard()
    {
        Name = "Charge";
        Cost = 1;
        Type = CardType.Charge;
    }

    public override void Resolve(Card opponentCard, Character owner, Character opponent)
    {
        owner.ConsumeChargeBuff();

        //"Charge" failed when get attacked
        if (opponentCard != null && opponentCard.Type == CardType.Attack)
        {
            return;
        }

        owner.SetChargeBuff(2);
    }
}
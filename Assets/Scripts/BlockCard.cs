using UnityEngine;

public class BlockCard : Card
{
    public BlockCard()
    {
        Name = "Block";
        Cost = 1;
        Type = CardType.Block;
    }

    public override void Resolve(Card opponentCard, Character owner, Character opponent)
    {
        owner.ConsumeChargeBuff();
        //"Block" refund the energy (and the attack failed)
        if (opponentCard != null && opponentCard.Type == CardType.Attack)
        {
            owner.GainEnergy(Cost);
        }
    }
}

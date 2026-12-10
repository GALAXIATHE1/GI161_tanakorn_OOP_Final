using UnityEngine;

//ประเภท Card
public enum CardType{Attack, Block, Parry, Charge}

//Abstract Class ของ Card ในเกม
public abstract class Card
{
    public string Name{get; protected set;}
    public int Cost{get; protected set;}
    public CardType Type {get; protected set;}

    public abstract void Resolve(Card opponentCard, Character owner, Character opponent);
}


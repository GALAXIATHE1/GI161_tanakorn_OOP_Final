using UnityEngine;
using System.Collections.Generic;

public class Deck
{
    private List<Card> allCards = new List <Card>();

    //นับการ์ดใน Deck
    public int Count
    {
        get
        {
            return allCards.Count;
        }
    }

    public void AddCard(Card card)
    {
        allCards.Add(card);
    }

    //เมื่อจบ Turn เก็บการ์ดทั้งหมดกลับกอง สับ แล้วจั่วขึ้นตาใหม่
    public List<Card> DrawHand(int handSize)
    {
        List<Card> shuffled = new List<Card>(allCards);

        //Fisher-Yates shuffle (AI assisted)
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Card temp = shuffled[i];
            shuffled[i] = shuffled[j];
            shuffled[j] = temp;
        }

        //wont ask for more cards than the deck has. even though the current game might not need this kind of handling  
        int count = Mathf.Min(handSize, shuffled.Count);
        return shuffled.GetRange(0, count);
    }

    //Cards in a starting deck
    public static Deck CreateStarterDeck()
    {
        Deck deck = new Deck();
        for (int i = 0; i < 6; i++) deck.AddCard(new AttackCard());
        for (int i = 0; i < 4; i++) deck.AddCard(new BlockCard());
        for (int i = 0; i < 3; i++) deck.AddCard(new ParryCard());
        for (int i = 0; i < 3; i++) deck.AddCard(new ChargeCard());
        return deck;
    }
}

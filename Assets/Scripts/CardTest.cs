using UnityEngine;
using System.Collections.Generic;

public class CardTest : MonoBehaviour
{
    void Start()
{
    Deck deck = Deck.CreateStarterDeck();
    Debug.Log("Deck size: " + deck.Count + " (expected 16)");

    for (int round = 1; round <= 2; round++)
    {
        List<Card> hand = deck.DrawHand(5);
        string names = "";
        foreach (Card c in hand)
        {
            names += c.Name + " ";
        }
        Debug.Log("Hand " + round + " (" + hand.Count + " cards): " + names);
    }
}
}
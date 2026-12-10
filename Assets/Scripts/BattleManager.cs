using UnityEngine;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    public const int HandSize = 5;
    public const int EnergyPerTurn = 4;

    public Character Player {get; private set;}
    public Character Bot {get; private set;}
    public Timeline BattleTimeline {get; private set;}
    public List<Card> PlayerHand {get; private set;}
    public List<Card> BotHand {get; private set;}
    public BattleResult Result {get; private set;}
    public int TurnNumber {get; private set;}

    private Deck playerDeck;
    private Deck botDeck;
    private BotBrain botBrain;
    private int[] playerAttackCounts = new int[Timeline.SlotCount];
    private int turnsResolved;

    void Awake()
    {
        StartBattle();
    }

    public void StartBattle()
    {
        Player = new Character("Player", 10, 6, 4); //name, MaxHp, MaxEnergy, StartingEnergy
        Bot = new Character("Bot", 10, 6, 4);
        BattleTimeline = new Timeline();
        playerDeck = Deck.CreateStarterDeck();
        botDeck = Deck.CreateStarterDeck();
        Result = BattleResult.Ongoing;
        TurnNumber = 0;
        botBrain = new RandomBrain(); // test can change between RandomBrain() and SmartBrain() to compare
        playerAttackCounts = new int[Timeline.SlotCount];
        turnsResolved = 0;
        StartTurn();
    }

    private void StartTurn()
    {
        TurnNumber++;

        //Turn 1 ได้ Energy จาก StartingEnergy มา 6 อยู่แล้ว
        if (TurnNumber > 1)
        {
            Player.GainEnergy(EnergyPerTurn);
            Bot.GainEnergy(EnergyPerTurn);
        }

        BattleTimeline.Clear();
        PlayerHand = playerDeck.DrawHand(HandSize);
        BotHand = botDeck.DrawHand(HandSize);
    }

    // Player พยายามวางการ์ดจากมือไปยัง slot บน Timeline
    public bool TryPlacePlayerCard(int handIndex, int slot)
    {
        if (Result != BattleResult.Ongoing) return false;
        if (handIndex < 0 || handIndex >= PlayerHand.Count) return false;
        if (slot < 0 || slot >= Timeline.SlotCount) return false;
        if (BattleTimeline.GetPlayerCard(slot) != null) return false; // slot already occupied

        Card card = PlayerHand[handIndex];
        if (!Player.TrySpendEnergy(card.Cost)) return false; // not enough energy

        BattleTimeline.SetPlayerCard(slot, card);
        PlayerHand.RemoveAt(handIndex);
        return true;
    }

    // Remove a card from the player's slot and refund its energy cost
    public bool RemovePlayerCard(int slot)
    {
        if (Result != BattleResult.Ongoing) return false;
        if (slot < 0 || slot >= Timeline.SlotCount) return false;

        Card card = BattleTimeline.GetPlayerCard(slot);
        if (card == null) return false; // slot is empty

        BattleTimeline.SetPlayerCard(slot, null);
        Player.GainEnergy(card.Cost); // refund energy
        PlayerHand.Add(card); // return card to hand
        return true;
    }

    //Bot Behavior
    private void BotPlaceCards()
    {
        // Turn the counts into a rate from 0 to 1 per slot.
        float[] rates = new float[Timeline.SlotCount];
        for (int i = 0; i < rates.Length; i++)
        {
            rates[i] = turnsResolved > 0 ? (float)playerAttackCounts[i] / turnsResolved : 0f;
        }

        Card[] plan = botBrain.ChooseCards(BotHand, Bot.Energy, Timeline.SlotCount, rates);

        for (int slot = 0; slot < plan.Length; slot++)
        {
            Card card = plan[slot];
            if (card == null) continue;
            if (Bot.TrySpendEnergy(card.Cost))
            {
                BattleTimeline.SetBotCard(slot, card);
                BotHand.Remove(card);
            }
        }
    }

    // Remembers in which slots the player attacked this turn.
    private void RecordPlayerHabits()
    {
        turnsResolved++;
        for (int slot = 0; slot < Timeline.SlotCount; slot++)
        {
            Card c = BattleTimeline.GetPlayerCard(slot);
            if (c != null && c.Type == CardType.Attack) playerAttackCounts[slot]++;
        }
    }

    //End of Turn
    public BattleResult ResolveTurn()
    {
        if (Result != BattleResult.Ongoing) return Result;

        BotPlaceCards();

        for (int slot = 0; slot < Timeline.SlotCount; slot++)
        {
            BattleResult r = BattleTimeline.ResolveSlot(slot, Player, Bot);
            if (r != BattleResult.Ongoing)
            {
                Result = r;//someone won/draw, so stop resolving further slots
                return Result;
            }
        }

        RecordPlayerHabits();
        StartTurn();//nobody won, so start a new turn
        return Result;
    }


}

using UnityEngine;
using System.Collections.Generic;
using System.Collections;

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
    public bool IsResolving {get; private set;}
    public int CurrentSlot {get; private set;} = -1; // -1 = no slot being resolved, 0-3 = slot being resolved
    [SerializeField] private float slotDelay = 1.2f; //time between resolving each slot, in seconds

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
        IsResolving = false;
        CurrentSlot = -1;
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
        if (IsResolving) return false;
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
        if (IsResolving) return false;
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
    public void EndTurn()
    {
        if (Result != BattleResult.Ongoing || IsResolving) return;
        StartCoroutine(ResolveTurn());
    }

    private IEnumerator ResolveTurn()
    {
        IsResolving = true;
        BotPlaceCards(); // Bot วางการ์ดของมันลงบน Timeline
        yield return new WaitForSeconds(slotDelay);

        for (int slot = 0; slot < Timeline.SlotCount; slot++)
        {
            CurrentSlot = slot;
            BattleResult r = BattleTimeline.ResolveSlot(slot, Player, Bot);
            yield return new WaitForSeconds(slotDelay);

            if (r != BattleResult.Ongoing)
            {
                Result = r;
                CurrentSlot = -1;
                IsResolving = false;
                yield break;
            }
        }

        CurrentSlot = -1;
        RecordPlayerHabits();
        StartTurn();
        IsResolving = false;
    }


}

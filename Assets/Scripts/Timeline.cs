using UnityEngine;
public enum BattleResult { Ongoing, PlayerWins, BotWins, Draw }

public class Timeline
{
    public const int SlotCount = 4;

    // แยก array การ์ดฝั่ง Player กับ Bot
    private Card[] playerSlots = new Card[SlotCount];
    private Card[] botSlots = new Card[SlotCount];

    public void SetPlayerCard(int slot, Card card) { playerSlots[slot] = card; }
    public void SetBotCard(int slot, Card card) { botSlots[slot] = card; }
    public Card GetPlayerCard(int slot) { return playerSlots[slot]; }
    public Card GetBotCard(int slot) { return botSlots[slot]; }

    // method ใช้เคลียสนาม
    public void Clear()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            playerSlots[i] = null;
            botSlots[i] = null;
        }
    }

    // Resolve การ์ดทีละ slot ของทั้ง 2 ฝ่าย
    public BattleResult ResolveSlot(int slot, Character player, Character bot)
    {
        Card playerCard = playerSlots[slot];
        Card botCard = botSlots[slot];

        if (playerCard != null)
        {
            playerCard.Resolve(botCard, player, bot);
        }
        if (botCard != null)
        {
            botCard.Resolve(playerCard, bot, player);
        }

        // Check Hp หลัง Resolve ทีละ Slot ถ้ามีคนตายจะได้จบเกม
        if (player.IsDead() && bot.IsDead())
        {
            return BattleResult.Draw;
        }
        if (bot.IsDead())
        {
            return BattleResult.PlayerWins;
        }
        if (player.IsDead())
        {
            return BattleResult.BotWins;
        }
        
        return BattleResult.Ongoing;
    }
}
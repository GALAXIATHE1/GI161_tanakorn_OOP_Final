using UnityEngine;
using System.Collections.Generic;

public class CardTest : MonoBehaviour
{
    public BattleManager manager;
    void Start()
    {
        int safety = 0; // safety counter to prevent infinite loops
        while (manager.Result == BattleResult.Ongoing && safety < 30)
        {
            safety++;

            //Bot try to place cards on every slot(stupid bot)
            for (int slot = 0; slot < Timeline.SlotCount; slot++)
            {
                manager.TryPlacePlayerCard(0, slot);
            }

            Debug.Log("Turn " + manager.TurnNumber + " before resolve -> Player Hp " + manager.Player.Hp + ", Energy " + manager.Player.Energy + " | Bot Hp " + manager.Bot.Hp + ", Energy " + manager.Bot.Energy);

            manager.ResolveTurn();
        }
        
        Debug.Log("Battle finished: " + manager.Result + " | Player Hp " + manager.Player.Hp + ", Bot Hp " + manager.Bot.Hp);
    }
}
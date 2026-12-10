using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleUI : MonoBehaviour
{
    [SerializeField] private BattleManager manager;
    [SerializeField] private TMP_Text playerText;
    [SerializeField] private TMP_Text botText;
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private Button endTurnButton;
    void Start()
    {
        endTurnButton.onClick.AddListener(OnEndTurnClicked);
    }

    // Update is called once per frame
    void Update()
    {
        playerText.text = "PLAYER\nHP " + manager.Player.Hp + "/" + manager.Player.MaxHp + "\nEnergy " + manager.Player.Energy + "/" + manager.Player.MaxEnergy;
        if (manager.Player.ChargeBuff > 0)
        {
            playerText.text += "\nCharged +" + manager.Player.ChargeBuff;
        }

        botText.text = "BOT\nHP " + manager.Bot.Hp + "/" + manager.Bot.MaxHp + "\nEnergy " + manager.Bot.Energy + "/" + manager.Bot.MaxEnergy;

        if (manager.Result == BattleResult.Ongoing)
        {
            infoText.text = "Turn " + manager.TurnNumber;
            infoText.text = manager.IsResolving ? "Revealing..." : "Turn " + manager.TurnNumber;
        }
        else
        {
            infoText.text = "Result: " + manager.Result;
        }

        //Disable End Turn button if the battle is over
        endTurnButton.interactable = manager.Result == BattleResult.Ongoing && !manager.IsResolving;
    }

    private void OnEndTurnClicked()
    {
        manager.EndTurn();
    }
}

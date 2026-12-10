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
    [SerializeField] private Button restartButton;
    void Start()
    {
        endTurnButton.onClick.AddListener(OnEndTurnClicked);
        restartButton.onClick.AddListener(OnRestartClicked);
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
            infoText.text = ResultMessage(manager.Result);
        }

        //Disable End Turn button if the battle is over
        endTurnButton.interactable = manager.Result == BattleResult.Ongoing && !manager.IsResolving;

        //show RestartButton once game is over
        restartButton.gameObject.SetActive(manager.Result != BattleResult.Ongoing);
    }

    private void OnEndTurnClicked()
    {
        manager.EndTurn();
    }

    private void OnRestartClicked()
    {
        manager.StartBattle();
    }

    private string ResultMessage(BattleResult r)
    {
        switch (r)
        {
            case BattleResult.PlayerWins:
            return "YOU WINS!";

            case BattleResult.BotWins:
            return "YOU LOSE!";

            case BattleResult.Draw:
            return "DRAW!";

            default: return "";
        }
    }
}

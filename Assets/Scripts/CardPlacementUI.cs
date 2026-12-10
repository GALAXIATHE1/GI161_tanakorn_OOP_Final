using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class CardPlacementUI : MonoBehaviour
{
    [SerializeField] private BattleManager manager;
    [SerializeField] private Transform handPanel;
    [SerializeField] private Transform slotPanel;

    private Button[] handButtons;
    private Button[] slotButtons;
    private TMP_Text[] handLabels;
    private TMP_Text[] slotLabels;

    private int selectedHandIndex = -1; // -1 means no card selected
    private int lastTurn = -1;

    void Start()
    {
        handButtons = handPanel.GetComponentsInChildren<Button>(true);
        slotButtons = slotPanel.GetComponentsInChildren<Button>(true);
        handLabels = new TMP_Text[handButtons.Length];
        slotLabels = new TMP_Text[slotButtons.Length];

        for (int i = 0; i < handButtons.Length; i++)
        {
            int index = i;
            handLabels[i] = handButtons[i].GetComponentInChildren<TMP_Text>(true);
            handButtons[i].onClick.AddListener(() => OnHandClicked(index));
        }

        for (int i = 0; i < slotButtons.Length; i++)
        {
            int index = i;
            slotLabels[i] = slotButtons[i].GetComponentInChildren<TMP_Text>(true);
            slotButtons[i].onClick.AddListener(() => OnSlotClicked(index));
        }
    }

    // Update is called once per frame
    void Update()
    {
        //new turn = new hand, reset selection
        if (manager.TurnNumber != lastTurn)
        {
            lastTurn = manager.TurnNumber;
            selectedHandIndex = -1; // Reset selection at the start of a new turn
        }

        List<Card> hand = manager.PlayerHand;
        if (selectedHandIndex >= hand.Count) selectedHandIndex = -1;

        //show cards in hand
        for (int i = 0; i < handButtons.Length; i++)
        {
            if (i < hand.Count)
            {
                Card card = hand[i];
                handButtons[i].gameObject.SetActive(true);
                handLabels[i].text = card.Name + " (" + card.Cost + ")";
                handButtons[i].interactable = card.Cost <= manager.Player.Energy; // Disable button if not enough energy
                handButtons[i].image.color = (i == selectedHandIndex) ? Color.yellow : Color.white;
            }
            else
            {
                handButtons[i].gameObject.SetActive(false);
            }
        }

        //show cards on Timeline, show number if empty
        for (int s = 0; s < slotButtons.Length; s++)
        {
            Card placed = manager.BattleTimeline.GetPlayerCard(s);
            slotLabels[s].text = (placed == null) ? "Slot " + (s + 1) : placed.Name;
        }

    }

    private void OnHandClicked(int index)
    {
        if (manager.Result != BattleResult.Ongoing) return;
        selectedHandIndex = (selectedHandIndex == index) ? -1 : index;
    }

    private void OnSlotClicked(int slot)
    {
        if (manager.Result != BattleResult.Ongoing) return;

        if (selectedHandIndex >= 0)
        {
            //try to place the card. The manager checks energy and free slot.
            if (manager.TryPlacePlayerCard(selectedHandIndex, slot))
            {
                selectedHandIndex = -1; // Deselect after placing
            }
        }
        else
        {
            //try to remove the card from the slot
            manager.RemovePlayerCard(slot);
        }
    }
}

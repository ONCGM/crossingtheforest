using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns, destroys and controls cards placed on the game.
/// </summary>
public class CardController : MonoBehaviour {
    [Header("Components")]
    [SerializeField] private Transform frontRowParent;
    [SerializeField] private Transform backRowParent;

    [Header("Card Lists")]
    [SerializeField] private List<Card> frontRowCards;
    [SerializeField] private List<Card> backRowCards;

    /// <summary>
    /// Creates and spawns a card in game under one of the rows.
    /// </summary>
    /// <param name="card"> Card to gather info from. </param>
    /// <param name="frontRow"> Which row to spawn on. TRUE for front row (default). </param>
    public void InstantiateCard(CardInfo card, bool frontRow = true) {
        var newCard = Instantiate(card.CardPrefab, frontRow ? frontRowParent : backRowParent).GetComponent<Card>();
        newCard.Info = card;

        if(frontRow) frontRowCards.Add(newCard);
        else backRowCards.Add(newCard);
    }

    /// <summary>
    /// Searches for card based on object and removes it.
    /// </summary>
    /// <param name="card"> Card to remove. </param>
    /// <param name="frontRow"> From which row to remove it from. TRUE for front row (default). </param>
    public void DestroyCard(Card card, bool frontRow = true) {
        if(frontRow) {
            if(frontRowCards.Contains(card))
                frontRowCards.Remove(card);
        } else {
            if(backRowCards.Contains(card))
                backRowCards.Remove(card);
        }

        Destroy(card.gameObject);
    }

    /// <summary>
    /// Brings back row cards to the front after player choice.
    /// </summary>
    /// <param name="leftSide"> What side the player has chosen. TRUE for left side. </param>
    public void BringBackRowToFront(bool leftSide) {
        ClearFrontCards();

        if(leftSide) {
            for(int i = 0; i < 2; i++)
                frontRowCards.Add(backRowCards[i]);
        } else for(int i = 1; i < 3; i++)
                frontRowCards.Add(backRowCards[i]);

        ClearBackCards();
    }

    /// <summary>
    /// Clears the front card list. TODO: Play effects and save if needed.
    /// </summary>
    private void ClearFrontCards() {
        foreach(Card card in frontRowCards) {
            Destroy(card.gameObject);
        }

        frontRowCards.Clear();
        frontRowCards.TrimExcess();
    }
    
    /// <summary>
     /// Clears the back card list. TODO: Play effects and save if needed.
     /// </summary>
    private void ClearBackCards() {
        foreach(Card card in backRowCards) {
            Destroy(card.gameObject);
        }

        backRowCards.Clear();
        backRowCards.TrimExcess();
    }
}

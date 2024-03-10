using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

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

    [Header("Level Settings")]
    [SerializeField] private LevelSettings levelSettings;
    [SerializeField, Range(2, 4)] private int backRowCardAmount = 3;
    
    // Game was made to work with 2 cards, so this one is constant.
    // Left on a variable to make life easier in the future if this needs expansion.
    private const int frontRowCardAmount = 2;

    // Events

    /// <summary>
    /// Called by any card to notify the controller that it has been clicked.
    /// </summary>
    public static Action<int> OnCardInteraction;

    // Generate initial cards and prepare the game to start.
    private void Start() {
        PopulateCards();

        OnCardInteraction+= CardInteraction;
    }

    #region Card Instantiation

    /// <summary>
    /// Populates cards on game start.
    /// </summary>
    private void PopulateCards() {
        GenerateFrontRowCards();
        GenerateBackRowCards();
    }

    private void GenerateFrontRowCards() {
        ClearFrontCards();

        for (int i = 0; i < frontRowCardAmount; i++) {
            var newCard = levelSettings.EnemySpawnChance < Random.value ?
                levelSettings.EnemyCards[Random.Range(0, levelSettings.EnemyCards.Count)] :
                levelSettings.ItemCards[Random.Range(0, levelSettings.ItemCards.Count)];

            InstantiateCard(newCard, true);
        }

        foreach(var card in frontRowCards) card.Interactable = true;
    }

    private void GenerateBackRowCards() {
        ClearBackCards();

        for(int i = 0; i < backRowCardAmount; i++) {
            var newCard = levelSettings.EnemySpawnChance<Random.value ?
                levelSettings.EnemyCards[Random.Range(0, levelSettings.EnemyCards.Count)] :
                levelSettings.ItemCards[Random.Range(0, levelSettings.ItemCards.Count)];

            InstantiateCard(newCard, false);
        }
    }


    /// <summary>
    /// Creates and spawns a card in game under one of the rows.
    /// </summary>
    /// <param name="card"> Card to gather info from. </param>
    /// <param name="frontRow"> Which row to spawn on. TRUE for front row (default). </param>
    public void InstantiateCard(CardInfo card, bool frontRow = true) {
        var newCard = Instantiate(card.CardPrefab, frontRow ? frontRowParent : backRowParent).GetComponent<Card>();
        newCard.SetCardInfo(card);
        newCard.SetCardID(frontRow ? frontRowCards.Count : backRowCards.Count);
        Debug.Log(newCard.Id);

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

    #endregion

    #region Card Interaction and Control

    private void CardInteraction(int index) {
        Debug.Log(index);
        BringBackRowToFront(Mathf.Clamp(index, 0, frontRowCards.Count));
    }

    /// <summary>
    /// Brings back row cards to the front after player choice.
    /// </summary>
    /// <param name="playerCardPosition"> What side the player has chosen. 0 - Left, 1 - Right. </param>
    public void BringBackRowToFront(int playerCardPosition) {
        ClearFrontCards();

        switch(playerCardPosition) {
            case 0:
                MoveBackCards(backRowCards[0]);
                MoveBackCards(backRowCards[1]);
                break;
            case 1:
                MoveBackCards(backRowCards[1]);
                MoveBackCards(backRowCards[2]);
                break;
            default:
                MoveBackCards(backRowCards.First());
                MoveBackCards(backRowCards.Last());
                break;
        }

        ClearBackCards();

        foreach(var card in frontRowCards) card.Interactable=true;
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
        foreach(Card card in backRowCards.FindAll(x => !frontRowCards.Contains(x))) {
            Destroy(card.gameObject);
        }

        backRowCards.Clear();
        backRowCards.TrimExcess();
    }

    /// <summary>
    /// Moves the back card to the front card list. TODO: Play effects and save if needed.
    /// </summary>
    private void MoveBackCards(Card card) {
        frontRowCards.Add(card);
        card.transform.SetParent(frontRowParent);
    }

    #endregion
}

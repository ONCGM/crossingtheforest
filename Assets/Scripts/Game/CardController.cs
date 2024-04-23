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

    // Fields.
    private int currentBattle = 0;
    private int playerHealth = 20;
    
    /// <summary>
    /// The current battle of the game.
    /// </summary>
    public int CurrentBattle { get => currentBattle; set => currentBattle = value; }

    // Events.

    /// <summary>
    /// Called by any card to notify the controller that it has been clicked.
    /// </summary>
    public static Action<int> OnCardInteraction;


    // Generate initial cards and prepare the game to start.
    private void Start() {
        ClearAllCards();
        PopulateCards();
        LoadLevelSettings();

        // Events.
        OnCardInteraction += CardInteraction;

        // UI Updates.
        GameMenuController.UpdateBattleUI?.Invoke(currentBattle, levelSettings.TotalLevelBattles);
        GameMenuController.UpdateHealthUI?.Invoke(playerHealth);
        GameMenuController.UpdateDamageUI?.Invoke(levelSettings.PlayerDamage);

        Invoke(nameof(DoubleCheckUiUpdate), 0.25f);
    }

    /// <summary>
    /// Triggered with a delay to be sure the UI is updated.
    /// </summary>
    private void DoubleCheckUiUpdate() {
        // UI Updates.
        GameMenuController.UpdateBattleUI?.Invoke(currentBattle, levelSettings.TotalLevelBattles);
        GameMenuController.UpdateHealthUI?.Invoke(playerHealth);
        GameMenuController.UpdateDamageUI?.Invoke(levelSettings.PlayerDamage);
    }

    #region Card Instantiation

    /// <summary>
    /// Loads the player health and other level settings.
    /// </summary>
    private void LoadLevelSettings() {
        currentBattle = 0;
        playerHealth = levelSettings.PlayerHealth;
    }

    /// <summary>
    /// Populates cards on game start.
    /// </summary>
    private void PopulateCards() {
        GenerateFirstFrontRowCards();
        GenerateBackRowCards();
    }

    /// <summary>
    /// Chooses the first two enemy cards to place on the front row.
    /// Removes the previous cards. 
    /// </summary>
    private void GenerateFirstFrontRowCards() {
        // Clear the current cards.
        ClearFrontCards();

        // Spawn new cards from a random chance. 
        for(int i = 0; i < frontRowCardAmount; i++) {
            var newCard = levelSettings.EnemyCards[Random.Range(0, levelSettings.EnemyCards.Count)];

            // Spawn the card, set it to the front row and its
            // interactable flag as they are on the playing field.
            InstantiateCard(newCard, true, true);
        }
    }

    /// <summary>
    /// Chooses two cards to place on the front row.
    /// Removes the previous cards. 
    /// </summary>
    private void GenerateFrontRowCards() {
        // Clear the current cards.
        ClearFrontCards();

        // Spawn new cards from a random chance. 
        for (int i = 0; i < frontRowCardAmount; i++) {
            var newCard = levelSettings.EnemySpawnChance < Random.value ?
                levelSettings.EnemyCards[Random.Range(0, levelSettings.EnemyCards.Count)] :
                levelSettings.ItemCards[Random.Range(0, levelSettings.ItemCards.Count)];

            // Spawn the card, set it to the front row and its
            // interactable flag as they are on the playing field.
            InstantiateCard(newCard, true, true);
        }
    }

    /// <summary>
    /// Populates the back row of cards with the defined amount.
    /// Will clear current cards in the list.
    /// </summary>
    private void GenerateBackRowCards() {
        // Clean the card from game and list.
        ClearAllBackCards();

        // Instantiate new card from random chance.
        for(int i = 0; i < backRowCardAmount; i++) {
            var newCard = levelSettings.EnemySpawnChance<Random.value ?
                levelSettings.EnemyCards[Random.Range(0, levelSettings.EnemyCards.Count)] :
                levelSettings.ItemCards[Random.Range(0, levelSettings.ItemCards.Count)];

            // Create card on back row and keep it locked from interaction. 
            InstantiateCard(newCard, false, false);
        }
    }

    /// <summary>
    /// Populates the back row of cards with the needed amount to fill the max.
    /// Will clear current duplicate cards in the list.
    /// </summary>
    private void FillBackRowCards() {
        // Clean the card from game and list.
        if(CurrentBattle >= levelSettings.TotalLevelBattles) return;

        // Instantiate new card from random chance.
        for(int i = backRowCards.Count; i < backRowCardAmount; i++) {
            var newCard = levelSettings.EnemySpawnChance > Random.value ?
                levelSettings.EnemyCards[Random.Range(0, levelSettings.EnemyCards.Count)] :
                levelSettings.ItemCards[Random.Range(0, levelSettings.ItemCards.Count)];

            // Create card on back row and keep it locked from interaction. 
            InstantiateCard(newCard, false, false);
        }
    }


    /// <summary>
    /// Creates and spawns a card in game under one of the rows.
    /// </summary>
    /// <param name="card"> Card to gather info from. </param>
    /// <param name="frontRow"> Which row to spawn on. TRUE for front row (default). </param>
    /// <param name="interactable"> Enable interactions with card. Defaults to false. </param>
    public void InstantiateCard(CardInfo card, bool frontRow = true, bool interactable = false) {
        // Create the card and grab the refence.
        var newCard = Instantiate(card.CardPrefab, frontRow ? frontRowParent : backRowParent).GetComponent<Card>();

        // Update the card info and id and interaction flag.
        newCard.SetCardInfo(card);
        newCard.SetCardID(frontRow ? frontRowCards.Count : backRowCards.Count);
        newCard.Interactable = interactable;
        newCard.Health = card.Health;

        // Add it to the appropriate list of cards.
        if(frontRow) frontRowCards.Add(newCard);
        else backRowCards.Add(newCard);
    }

    /// <summary>
    /// Searches for card based on object and removes it.
    /// </summary>
    /// <param name="card"> Card to remove. </param>
    /// <param name="frontRow"> From which row to remove it from. TRUE for front row (default). </param>
    public void DestroyCard(Card card, bool frontRow = true) {
        // Remove card from list it is present on.
        if(frontRow) {
            if(frontRowCards.Contains(card))
                frontRowCards.Remove(card);
        } else {
            if(backRowCards.Contains(card))
                backRowCards.Remove(card);
        }

        // Queue for Unity destruction.
        Destroy(card.gameObject);
    }

    #endregion

    #region Card Interaction and Control

    /// <summary>
    /// Controls the behaviour on a card that was clicked in the front row.
    /// </summary>
    /// <param name="index"> Card index that triggered the action. </param>
    private void CardInteraction(int index) {
        if(ApplyCardEffects(index)) {

            BringBackRowToFront(Mathf.Clamp(index, 0, frontRowCards.Count));

            FillBackRowCards();

            UpdateBattleCount();
        }
    }

    /// <summary>
    /// Applies the cards effects to the player health and so on.
    /// Returns true if the card has been destroyed.
    /// </summary>
    private bool ApplyCardEffects(int index) {
        var canMoveToNextBattle = false;

        try {
            switch(frontRowCards[index].Info.Type) {
                case CardType.Enemy:
                    playerHealth -= frontRowCards[index].Info.Damage;
                    if(playerHealth <= 0) {
                        EndGame(false);
                        return false;
                    }

                    if(frontRowCards[index].ApplyDamage(levelSettings.PlayerDamage))
                        canMoveToNextBattle = true;
                    break;
                case CardType.Item:
                    playerHealth = Mathf.Clamp(playerHealth + frontRowCards[index].Info.Health, 0, levelSettings.PlayerHealth);
                    canMoveToNextBattle = true;
                    break;
            }
        } catch(Exception e) {
            Debug.LogError("An error occurred in ApplyCardEffects: " + e.Message);

            currentBattle--;
            ClearAllCards();
            PopulateCards();
        }
        

        GameMenuController.UpdateHealthUI?.Invoke(playerHealth);

        return canMoveToNextBattle;
    }

    /// <summary>
    /// Triggers the end game with the victory or defeat screen.
    /// </summary>
    /// <param name="victory"> True for glory. </param>
    private void EndGame(bool victory) {
        GameMenuController.OpenEndGame?.Invoke(victory);
        GameManager.SaveGameFile();
    }

    /// <summary>
    /// Updates the battle counter and check for victory condition.
    /// </summary>
    private void UpdateBattleCount() {
        CurrentBattle++;

        if(CurrentBattle <= levelSettings.TotalLevelBattles) {
            GameMenuController.UpdateBattleUI?.Invoke(currentBattle, levelSettings.TotalLevelBattles);
        } else {
            LockAllCards();
            GameMenuController.OpenEndGame?.Invoke(true);
            GameManager.UnlockLevelAndSave(levelSettings.NextLevelToUnlock);
        }
    }

    /// <summary>
    /// Locks all cards interactions on end game or pause.
    /// </summary>
    private void LockAllCards() {
        foreach(var card in frontRowCards) card.Interactable = false;
        foreach(var card in backRowCards) card.Interactable = false;
    }

    /// <summary>
    /// Unlocks all front row cards interactions on end game or pause.
    /// </summary>
    private void UnlockAllCards() {
        foreach(var card in frontRowCards) card.Interactable = true;
    }

    /// <summary>
    /// Brings back row cards to the front after player choice.
    /// </summary>
    /// <param name="playerCardPosition"> What side the player has chosen. 0 - Left, 1 - Right. </param>
    public void BringBackRowToFront(int playerCardPosition) {
        // Clear cards in front.
        ClearFrontCards();

        // Move cards based on player choice.
        switch(playerCardPosition) {
            case 0: // Left - Middle cards.
                MoveBackCards(backRowCards[0]);
                MoveBackCards(backRowCards[1]);
                break;
            case 1: // Middle - Right cards.
                MoveBackCards(backRowCards[1]);
                MoveBackCards(backRowCards[2]);
                break;
            default: // If something goes wrong, try to pick first and last index.
                MoveBackCards(backRowCards.First());
                MoveBackCards(backRowCards.Last());
                break;
        }

        // Removed cards that went to the front row.
        // Only do this after a complete move so we don't remove 
        // card that will be moved forward.
        ClearDiscardedBackCards();

        // Set all to interactable.
        foreach(var card in frontRowCards) card.Interactable=true;
    }

    /// <summary>
    /// Clears the front card list.
    /// </summary>
    private void ClearFrontCards() {
        // Destroy all cards.
        for(int i = 0; i < frontRowCards.Count; i++) {
            if(frontRowCards[i] != null && frontRowCards[i].gameObject != null)
                Destroy(frontRowCards[i].gameObject);
        }

        // Clear list from any remainder reference.
        frontRowCards.Clear();
        frontRowCards.TrimExcess();
    }

    /// <summary>
    /// Clears all the back card list and destroys them.
    /// </summary>
    private void ClearAllFrontCards() {
        // Destroy all cards in the list.
        foreach(Card card in frontRowCards) {
            Destroy(card.gameObject);
        }

        // Clear any remainders and trim. 
        frontRowCards.Clear();
        frontRowCards.TrimExcess();
    }

    /// <summary>
    /// Clears the back cards the player didn't choose from the list.
    /// </summary>
    private void ClearDiscardedBackCards() {
        // Only trim, not need to wipe it yet.
        backRowCards.TrimExcess();

        // Search for any card that is not present.
        foreach(Card card in backRowCards.FindAll(x => !frontRowCards.Contains(x))) {
            Destroy(card.gameObject);
        }

        // Clear list.
        backRowCards.Clear();
    }

    /// <summary>
    /// Clears all the back card list and destroys them.
    /// </summary>
    private void ClearAllBackCards() {
        // Destroy all cards in the list.
        foreach(Card card in backRowCards) {
            Destroy(card.gameObject);
        }

        // Clear any remainders and trim. 
        backRowCards.Clear();
        backRowCards.TrimExcess();
    }

    /// <summary>
    /// Clears all cards and deletes the objects if there are any.
    /// </summary>
    private void ClearAllCards() {
        ClearAllFrontCards();
        ClearAllBackCards();
    }

    /// <summary>
    /// Moves the back card to the front card list and updates its parent.
    /// This does not destroys it.
    /// </summary>
    private void MoveBackCards(Card card) {
        frontRowCards.Add(card);
        card.transform.SetParent(frontRowParent);
        card.PlayCardFrontTransition();
        card.SetCardID(frontRowCards.IndexOf(card));
    }

    #endregion
}

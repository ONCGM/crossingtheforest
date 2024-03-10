using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using static UnityEngine.Rendering.DebugUI;

/// <summary>
/// Populates and controls any behaviour inherent to a given card.
/// </summary>
public class Card : MonoBehaviour, IPointerClickHandler {
    [Header("Settings")]
    [SerializeField] private CardInfo info;

    [Header("Components")]
    [SerializeField] private Image foreground;
    [SerializeField] private Image illustrationIcon,
                                   leftIcon,
                                   rightIcon;
    [SerializeField] private TextMeshProUGUI nameText, 
                                             attackText,
                                             healthText;

    // Fields.

    /// <summary>
    /// The Scriptable of this Card, holding its values and stats.
    /// </summary>
    public CardInfo Info { get => info; }

    public void SetCardInfo(CardInfo value) {
        info = value; 
        UpdateCardUI(); 
    }

    /// <summary>
    /// Can this card be interacted with.
    /// </summary>
    public bool Interactable { get; set; }

    /// <summary>
    /// The id of this card. In other words, the order it was created.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Updates the card ID.
    /// </summary>
    /// <param name="value"> New ID. </param>
    public void SetCardID(int value) => Id = value;

    // Configures the card information to the card UI.
    private void Start() {
        UpdateCardUI();
    }

    /// <summary>
    /// Matches the UI to the CardInfo stats.
    /// </summary>
    private void UpdateCardUI() {
        if(Info == null) {
#if UNITY_EDITOR
            Debug.LogWarning($"Can't update UI, CardInfo is null on {gameObject}.");
#endif
            return;
        }

        // Update component images, state and text.
        // Using try to throw error if it fails but continue playing still.
        try {
            foreground.sprite=Info.Foreground;
            illustrationIcon.sprite=Info.Illustration;
            leftIcon.sprite=Info.LeftIcon;

            switch(Info.Type) {
                case CardType.Enemy:
                    leftIcon.enabled=true;
                    attackText.alpha=1f;
                    break;
                case CardType.Item:
                    leftIcon.enabled=false;
                    attackText.alpha=0f;
                    break;
                default:
                    leftIcon.enabled=true;
                    attackText.alpha=1f;
                    break;
            }

            rightIcon.sprite=Info.RightIcon;

            nameText.text=$"{Info.Title}";
            attackText.text=$"{Info.Damage}";
            healthText.text=$"{Info.Health}";
        } catch(System.Exception e) {
#if UNITY_EDITOR
            Debug.LogError($"Missing reference or context on {gameObject}.");
            Debug.LogException(e, this);
#endif
            return;
        }        
    }

    #region Input detection

    // Notify CardController this card has been clicked.
    public void OnPointerClick(PointerEventData eventData) {
        if(!Interactable) return;

        CardController.OnCardInteraction?.Invoke(Id);
    }

    #endregion
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Populates and controls any behaviour inherent to a given card.
/// </summary>
public class Card : MonoBehaviour {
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

    /// <summary>
    /// The Scriptable of this Card, holding its values and stats.
    /// Automatically triggers UI update on change.
    /// </summary>
    public CardInfo Info { get => info; set { info = value; UpdateCardUI(); } }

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
}

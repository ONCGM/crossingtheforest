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

    // Configures the card information to the card UI.
    private void Start() {
        ConfigureCardUI();
    }

    private void ConfigureCardUI() {
        if(info is null) return;

        if(foreground) foreground.sprite = info.CardForeground;
        if(illustrationIcon) illustrationIcon.sprite = info.CardIllustration;

        if(leftIcon) {
            leftIcon.sprite = info.CardLeftIcon;

            switch(info.CardType) {
                case CardType.Enemy:
                    leftIcon.enabled = true;
                    attackText.alpha = 1f;
                    break;
                case CardType.Item:
                    leftIcon.enabled = false;
                    attackText.alpha = 0f;
                    break;
                default:
                    leftIcon.enabled = true;
                    attackText.alpha = 1f;
                    break;
            }
        }

        if(rightIcon) rightIcon.sprite = info.CardRightIcon;

        if(nameText) nameText.text = $"{info.CardName}";
        if(attackText) attackText.text = $"{info.CardDamage}";
        if(healthText) healthText.text = $"{info.CardHealth}";
    }
}

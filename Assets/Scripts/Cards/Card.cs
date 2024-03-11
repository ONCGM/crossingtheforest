using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using DG.Tweening;

/// <summary>
/// Populates and controls any behaviour inherent to a given card.
/// </summary>
public class Card : MonoBehaviour, IPointerClickHandler {
    [Header("Settings")]
    [SerializeField] private CardInfo info;

    [Header("Animation Settings")]
    [SerializeField, Range(0.1f, 1.2f)] private float animDuration = 0.42f;
    [SerializeField, Range(0.4f, 1f)] private float animBackRowAlphaAmount = 0.6f;
    [SerializeField] private Vector3 animScaleAmount = new Vector3(0.4f, 0.4f, 0.4f);
    [SerializeField] private Vector3 animScaleBackRowAmount = new Vector3(0.4f, 0.4f, 0.4f);

    [Header("Components")]
    [SerializeField] private Image foreground;
    [SerializeField] private Image illustrationIcon,
                                   leftIcon,
                                   rightIcon;
    [SerializeField] private TextMeshProUGUI nameText, 
                                             attackText,
                                             healthText;

    private CanvasGroup canvasGroup;

    // Fields.
    /// <summary>
    /// The Scriptable of this Card, holding its values and stats.
    /// </summary>
    public CardInfo Info { get => info; }

    /// <summary>
    /// Updates the card ScriptableObject with its stats.
    /// Also trigger an UI update after the change.
    /// </summary>
    /// <param name="value"> CardInfo to update to. </param>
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
    /// The card health.
    /// </summary>
    public int Health { get; set; }

    /// <summary>
    /// Updates the card ID.
    /// </summary>
    /// <param name="value"> New ID. </param>
    public void SetCardID(int value) => Id = value;

    // Configures the card information to the card UI.
    // Also trigger animation.
    private void Start() {
        // Get reference.
        canvasGroup = GetComponent<CanvasGroup>();

        // Update UI.
        UpdateCardUI();

        // Animate fade.
        canvasGroup.alpha = 0f;
        canvasGroup.DOFade(Interactable ? 1f : animBackRowAlphaAmount, animDuration);

        // Animate scaling.
        transform.localScale = animScaleAmount;
        transform.DOScale(Interactable ? Vector3.one : animScaleBackRowAmount, animDuration);
    }

    /// <summary>
    /// Animates the card for some feedback it moved to the front playing field.
    /// </summary>
    public void PlayCardFrontTransition() {
        transform.DOScale(Vector3.one, animDuration);
        canvasGroup.DOFade(1f, animDuration);
    }

    // Clear tweens.
    private void OnDestroy() {
        DOTween.Kill(transform);
        DOTween.Kill(canvasGroup);
    }

    /// <summary>
    /// Damages the card. Returns TRUE if card is killed.
    /// Updates card UI as well.
    /// </summary>
    /// <param name="damage"> Amount of damage. </param>
    public bool ApplyDamage(int damage) {
        Health -= damage;
        healthText.text = Health.ToString();

        if(Health > 0) return false;
        else return true;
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

        // Passes an number id that correspond to this card
        // order on screen so we can know if the player clicked
        // on the left or right card.
        CardController.OnCardInteraction?.Invoke(Id);
    }

    #endregion
}

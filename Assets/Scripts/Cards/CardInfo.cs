using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The card object scriptable class.
/// </summary>
[CreateAssetMenu(fileName = "card_", menuName = "Scriptable Objects/Card")]
public class CardInfo : ScriptableObject {
    [Header("Settings")]
    [SerializeField, TextArea(1, 2)] private string cardName;
    [SerializeField, TextArea(2, 5)] private string cardDescription;
    [SerializeField] private CardType cardType;
    [SerializeField, Range(0, 99)] private int cardHealth;
    [SerializeField, Range(0, 99)] private int cardDamage;

    [Header("References")]
    [SerializeField] private Sprite cardForeground;
    [SerializeField] private Sprite cardIllustration;
    [SerializeField] private Sprite cardLeftIcon;
    [SerializeField] private Sprite cardRightIcon;
    [SerializeField] private GameObject cardPrefab;

    // Fields.
    public string CardName { get { return cardName; } set {  cardName = value; } }
    public string CardDescription { get {  return cardDescription; } set { cardDescription = value; } }
    public CardType CardType { get { return cardType; } set { cardType = value; } }
    public int CardHealth { get {  return cardHealth; } set { cardHealth = value; } }
    public int CardDamage { get {  return cardDamage; } set { cardDamage = value; } }
    public Sprite CardForeground { get { return cardForeground; } set { cardForeground = value; } }
    public Sprite CardIllustration { get { return cardIllustration; } set { cardIllustration = value; } }
    public Sprite CardLeftIcon { get { return cardLeftIcon; } set { cardLeftIcon = value; } }
    public Sprite CardRightIcon { get { return cardRightIcon; } set { cardRightIcon = value; } }
    public GameObject CardPrefab { get {  return cardPrefab; } set { cardPrefab = value; } }
}

/// <summary>
/// Enumerator that defines all the available card types.
/// </summary>
[System.Serializable, UnityEngine.SerializeField]
public enum CardType {
    Enemy,
    Item
}
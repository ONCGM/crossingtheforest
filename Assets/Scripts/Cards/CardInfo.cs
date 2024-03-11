using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The card object scriptable class.
/// </summary>
[CreateAssetMenu(fileName = "card_", menuName = "Scriptable Objects/Card")]
public class CardInfo : ScriptableObject {
    [Header("Settings")]
    [SerializeField, TextArea(1, 2)] private string title;
    [SerializeField, TextArea(2, 5)] private string description;
    [SerializeField] private CardType type;
    [SerializeField, Range(0, 99)] private int health;
    [SerializeField, Range(0, 99)] private int damage;

    [Header("References")]
    [SerializeField] private Sprite foreground;
    [SerializeField] private Sprite illustration;
    [SerializeField] private Sprite leftIcon;
    [SerializeField] private Sprite rightIcon;
    [SerializeField] private GameObject cardPrefab;

    // Fields.

    /// <summary>
    /// What is the name of this card or its title.
    /// </summary>
    public string Title { get { return title; } set {  title = value; } }

    /// <summary>
    /// A short description about the card.
    /// </summary>
    public string Description { get {  return description; } set { description = value; } }

    /// <summary>
    /// What is this card type, i.e. is it an enemy or an item or something else.
    /// </summary>
    public CardType Type { get { return type; } set { type = value; } }

    /// <summary>
    /// How much health does this card have.
    /// </summary>
    public int Health { get {  return health; } set { health = value; } }

    /// <summary>
    /// Whats the amount of damage this card will cause on the player per turn movement.
    /// This value is used in reverse if the card is a item that regenerates health for instance.
    /// </summary>
    public int Damage { get {  return damage; } set { damage = value; } }

    /// <summary>
    /// Image to update the card foreground image when created.
    /// </summary>
    public Sprite Foreground { get { return foreground; } set { foreground = value; } }

    /// <summary>
    /// Image to update the enemy / item card illustration when created.
    /// </summary>
    public Sprite Illustration { get { return illustration; } set { illustration = value; } }

    /// <summary>
    /// Image to update the left card icon when created.
    /// </summary>
    public Sprite LeftIcon { get { return leftIcon; } set { leftIcon = value; } }

    /// <summary>
    /// Image to update the right card icon when created.
    /// </summary>
    public Sprite RightIcon { get { return rightIcon; } set { rightIcon = value; } }

    /// <summary>
    /// The prefab to instantiate the card.
    /// </summary>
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
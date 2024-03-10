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
    public string Title { get { return title; } set {  title = value; } }
    public string Description { get {  return description; } set { description = value; } }
    public CardType Type { get { return type; } set { type = value; } }
    public int Health { get {  return health; } set { health = value; } }
    public int Damage { get {  return damage; } set { damage = value; } }
    public Sprite Foreground { get { return foreground; } set { foreground = value; } }
    public Sprite Illustration { get { return illustration; } set { illustration = value; } }
    public Sprite LeftIcon { get { return leftIcon; } set { leftIcon = value; } }
    public Sprite RightIcon { get { return rightIcon; } set { rightIcon = value; } }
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
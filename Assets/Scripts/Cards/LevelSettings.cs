using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Holds all cards available on a game level and per-type spawn chances.
/// </summary>
[CreateAssetMenu(fileName = "LevelSettings_", menuName = "Scriptable Objects/Level Settings")]
public class LevelSettings : ScriptableObject {
    [Header("Lore Text")]
    [SerializeField, TextArea(1, 2)] private string title;
    [SerializeField, TextArea(2, 6)] private string description;

    [Header("Objective Settings")]
    [SerializeField, Range(1, 30)] private int totalLevelBattles = 5;
    [SerializeField, Range(1, 5)] private int nextLevelToUnlock = 2;

    [Header("Player Settings")]
    [SerializeField, Range(1, 50)] private int playerHealth = 25;
    [SerializeField, Range(1, 50)] private int playerDamage = 5;

    [Header("Spawn Settings")]
    [SerializeField, Range(0.0f, 1f)] private float enemySpawnChance = 0.65f;
    [SerializeField, Range(0.0f, 1f)] private float itemSpawnChance = 0.35f;

    [Header("Available Cards")]
    [SerializeField] private List<CardInfo> enemyCards = new List<CardInfo>();
    [SerializeField] private List<CardInfo> itemCards = new List<CardInfo>();

    /// <summary>
    /// The name or title of a level.
    /// </summary>
    public string Title { get => title; set => title=value; }

    /// <summary>
    /// A brief text description of a level.
    /// </summary>
    public string Description { get => description; set => description=value; }

    /// <summary>
    /// How many step or battles does the player need to win to reach the end of a level.
    /// Think of each number as a row of 3 cards, in which the player 
    /// will choose to interact with 2 at a time per step.
    /// </summary>
    public int TotalLevelBattles { get => totalLevelBattles; set => totalLevelBattles = Mathf.Clamp(value, 0, 49); }

    /// <summary>
    /// What level to unlock next for the player.
    /// </summary>
    public int NextLevelToUnlock { get => nextLevelToUnlock; set => nextLevelToUnlock = value; }

    /// <summary>
    /// The starting player health.
    /// </summary>
    public int PlayerHealth { get => playerHealth; set => playerHealth = value; }

    /// <summary>
    /// Amount of damage the player does this level.
    /// </summary>
    public int PlayerDamage { get => playerDamage; set => playerDamage = value; }

    /// <summary>
    /// Chance to spawn an enemy card. From 0 - 1, 1 being 100%.
    /// </summary>
    public float EnemySpawnChance { get => enemySpawnChance; set => enemySpawnChance = Mathf.Clamp01(value); }

    /// <summary>
    /// Chance to spawn an item card. From 0 - 1, 1 being 100%.
    /// </summary>
    public float ItemSpawnChance { get => itemSpawnChance; set => itemSpawnChance = Mathf.Clamp01(value); }
    
    /// <summary>
    /// Enemy cards that can spawn on a given level. 
    /// </summary>
    public List<CardInfo> EnemyCards { get => enemyCards; set => enemyCards=value; }

    /// <summary>
    /// Item cards that can spawn on a given level.
    /// </summary>
    public List<CardInfo> ItemCards { get => itemCards; set => itemCards=value; }
}

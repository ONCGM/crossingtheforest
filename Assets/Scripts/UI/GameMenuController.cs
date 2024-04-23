using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using System;
using UnityEditor;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls and updates game hud and in-game restart trigger.
/// </summary>
public class GameMenuController : MonoBehaviour {
    [Header("Settings")]
    [SerializeField, Range(0.05f, 3f)] private float fadeDuration = 0.5f;
    [SerializeField, Range(1f, 7f)] private float musicFadeDuration = 5f;
    [SerializeField, Range(0.5f, 1f)] private float musTargetVolume = 1f;

    [Header("UI Strings")]
    [SerializeField, TextArea(1, 2)] private string remaingBattlesText = "Batalhas Restantes";
    [SerializeField, TextArea(1, 2)] private string endResultText = "Você";
    [SerializeField, TextArea(1, 2)] private string winText = "venceu! Parabéns.";
    [SerializeField, TextArea(1, 2)] private string loseText = "perdeu! Poxa...";

    [Header("Components")]
    [SerializeField] private GameObject continueButton;
    [SerializeField] private TextMeshProUGUI battleTextUI;
    [SerializeField] private TextMeshProUGUI healthTextUI,
                                             attackTextUI,
                                             endTextUI;
    [SerializeField] private FadeToBlack fadeController;
    [SerializeField] private CanvasGroup endGameCanvasGroup, 
                                         battleCanvasGroup;
    private AudioSource aSource;

    // Actions.
    public static Action<int, int> UpdateBattleUI;
    public static Action<int> UpdateHealthUI;
    public static Action<int> UpdateDamageUI;
    public static Action<bool> OpenEndGame;

    // Setup and configuration.
    private void Start() {
        // Gather references.
        fadeController = FindFirstObjectByType<FadeToBlack>();
        endGameCanvasGroup.alpha = 0f;
        endGameCanvasGroup.interactable = false;
        endGameCanvasGroup.blocksRaycasts = false;

        // Play and fade in the music.
        aSource = GetComponent<AudioSource>();
        aSource.DOFade(musTargetVolume, musicFadeDuration);

        // Subscribe to events.
        UpdateBattleUI += UpdateBattlesText;
        UpdateHealthUI += UpdateHealthText;
        UpdateDamageUI += UpdateAttackText;
        OpenEndGame += OpenEndMenu;
    }

    /// <summary>
    /// Updates the battle text UI dinamically.
    /// </summary>
    private void UpdateBattlesText(int current, int total) {
        if(battleTextUI) battleTextUI.text = $"{remaingBattlesText} {current}/{total}";
    }

    /// <summary>
    /// Updates the health text UI dinamically.
    /// </summary>
    private void UpdateHealthText(int current) {
        if(healthTextUI) healthTextUI.text = $"{current}";
    }

    /// <summary>
    /// Updates the attack text UI dinamically.
    /// </summary>
    private void UpdateAttackText(int current) {
        if(attackTextUI) attackTextUI.text = $"{current}";
    }

    /// <summary>
    /// Fades in the end menu.
    /// </summary>
    private void OpenEndMenu(bool victory) {
        endGameCanvasGroup.DOFade(1f, fadeDuration);
        endGameCanvasGroup.interactable = true;
        endGameCanvasGroup.blocksRaycasts = true;
        battleCanvasGroup.DOFade(0f, fadeDuration);

        // if(continueButton) continueButton.SetActive(victory);
        if(endTextUI) endTextUI.text = $"{endResultText} {(victory ? winText : loseText)}";
    }

    /// <summary>
    /// Loads a game level from scene id.
    /// </summary>
    /// <param name="level"> Scene id to load. </param>
    public void LoadGameLevel(int level) {
        aSource.DOFade(0f, fadeDuration);

        // Trigger fade to black.
        fadeController.FadeCanvas(false, () => {
            // Transition after fade is completed and load game scene.
            DOTween.KillAll(complete: false);
            // SceneManager.LoadSceneAsync(level, LoadSceneMode.Single);
            SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().buildIndex);
            Resources.UnloadUnusedAssets();
            SceneManager.LoadSceneAsync(level, LoadSceneMode.Single);
        }
        );
    }

    // Unsubs from events.
    private void OnDestroy() {
        UpdateBattleUI -= UpdateBattlesText;
        UpdateHealthUI -= UpdateHealthText;
        UpdateDamageUI -= UpdateAttackText;
        OpenEndGame -= OpenEndMenu;
    }

    /// <summary>
    /// Closes the game, both in Editor or Runtime.
    /// </summary>
    public void ExitGame() {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#endif

        Application.Quit();
    }
}

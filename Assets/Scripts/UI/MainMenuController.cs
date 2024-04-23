using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

/// <summary>
/// Controls the behaviour of the main menu buttons 
/// and all necessary transitions.
/// </summary>
public class MainMenuController : MonoBehaviour {
    [Header("Settings")]
    [SerializeField, Range(0.05f, 3f)] private float fadeDuration = 0.5f;
    [SerializeField, Range(1f, 7f)] private float musicFadeDuration = 5f;
    [SerializeField, Range(0.5f, 1f)] private float musTargetVolume = 1f;

    [Header("Components")]
    [SerializeField] private CanvasGroup menuCanvas;
    [SerializeField] private CanvasGroup instructionCanvas, levelsCanvas;
    [SerializeField] private Transform levelsParent;
    [SerializeField] private FadeToBlack fadeController;
    private AudioSource aSource;

    // Setup and configuration.
    private void Start() {
        fadeController = FindFirstObjectByType<FadeToBlack>();
        
        // Play and fade in the music.
        aSource = GetComponent<AudioSource>();
        aSource.DOFade(musTargetVolume, musicFadeDuration);


        // Disable all levels on the selection (to be sure).
        for(int i = 1; i < levelsParent.childCount; i++) {
            levelsParent.GetChild(i).gameObject.SetActive(false);
        }

        /* Enable unlocked levels.
        // Clamping to avoid out of bounds error.
        // (In case someone edits the save outside of the game).
        var unlockedLevels = Mathf.Clamp(GameManager.GameSave.levelsUnlocked, 0, levelsParent.childCount);
        for(int i = 0; i < unlockedLevels; i++) {
            levelsParent.GetChild(i).gameObject.SetActive(true);
        } */

        levelsParent.GetChild(0).gameObject.SetActive(true);
    }

    #region Menu Navigation
    /// <summary>
    /// Transitions and opens the level select panel.
    /// </summary>
    public void OpenLevels() {
        // Fade out menu.
        menuCanvas.DOFade(0f, fadeDuration);
        menuCanvas.blocksRaycasts = false;
        menuCanvas.interactable = false;

        // Fade in levels.
        levelsCanvas.DOFade(1f, fadeDuration).onComplete += () => {
            levelsCanvas.blocksRaycasts = true;
            levelsCanvas.interactable = true;
        };
    }

    /// <summary>
    /// Transitions and opens the instructions panel.
    /// </summary>
    public void OpenInstructions() {
        // Fade out menu.
        menuCanvas.DOFade(0f, fadeDuration);
        menuCanvas.blocksRaycasts = false;
        menuCanvas.interactable = false;

        // Fade in instructions.
        instructionCanvas.DOFade(1f, fadeDuration).onComplete += () => {
            instructionCanvas.blocksRaycasts = true;
            instructionCanvas.interactable = true;            
        };
    }

    /// <summary>
    /// Closes the instructions and levels and goes back to main menu.
    /// </summary>
    public void ReturnToMain() {
        // Fade out everyting but the start menu.
        instructionCanvas.DOFade(0f, fadeDuration);
        levelsCanvas.DOFade(0f, fadeDuration);

        // Fade in start menu and disable interaction on all others.
        menuCanvas.DOFade(1f, fadeDuration).onComplete += () => {
            levelsCanvas.blocksRaycasts = false;
            levelsCanvas.interactable = false;
            instructionCanvas.blocksRaycasts = false;
            instructionCanvas.interactable = false;
            menuCanvas.blocksRaycasts = true;
            menuCanvas.interactable = true;
        };
    }

    #endregion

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
            SceneManager.LoadSceneAsync(level, LoadSceneMode.Single);
            }
        );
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

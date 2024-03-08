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

    [Header("Components")]
    [SerializeField] private CanvasGroup menuCanvas;
    [SerializeField] private CanvasGroup instructionCanvas, levelsCanvas;
    [SerializeField] private Transform levelsParent;
    [SerializeField] private FadeToBlack fadeController;

    // Setup and configuration.
    private void Start() {
        fadeController = FindFirstObjectByType<FadeToBlack>();

        // TO-DO - Add save check to only show unlocked levels.
        for (int i = 1; i < levelsParent.childCount; i++) {
            levelsParent.GetChild(i).gameObject.SetActive(false);
        }
    }

    #region Menu Navigation
    /// <summary>
    /// Transitions and opens the level select panel.
    /// </summary>
    public void OpenLevels() {
        menuCanvas.DOFade(0f, fadeDuration);

        levelsCanvas.DOFade(1f, fadeDuration).onComplete += () => {
            levelsCanvas.blocksRaycasts = true;
            levelsCanvas.interactable = true;
            menuCanvas.blocksRaycasts = false;
            menuCanvas.interactable = false;
        };
    }

    /// <summary>
    /// Transitions and opens the instructions panel.
    /// </summary>
    public void OpenInstructions() {
        menuCanvas.DOFade(0f, fadeDuration);

        instructionCanvas.DOFade(1f, fadeDuration).onComplete += () => {
            instructionCanvas.blocksRaycasts = true;
            instructionCanvas.interactable = true;
            menuCanvas.blocksRaycasts = false; 
            menuCanvas.interactable = false;
        };
    }

    /// <summary>
    /// Closes the instructions and levels and goes back to main menu.
    /// </summary>
    public void ReturnToMain() {
        instructionCanvas.DOFade(0f, fadeDuration);

        levelsCanvas.DOFade(0f, fadeDuration);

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

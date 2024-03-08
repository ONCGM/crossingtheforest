using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls any transitions that need a complete screen fade using a canvas group.
/// Mainly used to change scenes or restarting game.
/// </summary>
public class FadeToBlack : MonoBehaviour {
    [Header("Settings")]
    [SerializeField] private bool startTransparent;
    [SerializeField] private bool playOnStart;
    [SerializeField, Range(0.1f, 1f)] private float fadeStartDelay = 0.35f;
    [SerializeField, Range(0.05f, 3f)] private float fadeDuration = 0.5f;

    // Components.
    private CanvasGroup canvasGroup;

    // Properties.
    private WaitForSeconds waitTime;

    // References and configuration
    private void Awake() {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = startTransparent ? 0f : 1f;
        waitTime = new WaitForSeconds(fadeStartDelay);
    }

    // Trigger animations if needed.
    private void Start() {
        // If set to play on object start, fade canvas to the inverse of its current alpha state.
        if (playOnStart) StartCoroutine(FadeCanvas(canvasGroup.alpha >= 0.95f ? true : false));
    }

    /// <summary>
    /// Fades the canvas from transparent to black or the reverse.
    /// </summary>
    /// <param name="transparent"> Transition to transparent. </param>
    private IEnumerator FadeCanvas(bool transparent) {
        yield return waitTime;
        AnimateFade(transparent ? 0f : 1f);
    }

    /// <summary>
    /// Fades the canvas from transparent to black or the reverse.
    /// </summary>
    /// <param name="transparent"> Transition to transparent. </param>
    /// <param name="callback"> Action or method to relay back completion. </param>
    public void FadeCanvas(bool transparent, Action callback) =>
        canvasGroup.DOFade(transparent ? 0f : 1f, fadeDuration).onComplete += () => callback?.Invoke();
    

    /// <summary>
    /// Animates the canvas with a fade to a desired alpha level.
    /// </summary>
    /// <param name="endValue"> Alpha level. </param>
    private void AnimateFade(float endValue) => canvasGroup.DOFade(endValue, fadeDuration);
}

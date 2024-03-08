using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls and moves a light point slowly given the parameters.
/// Main use on menu scene for sun shafts.
/// </summary>
public class WaveLight : MonoBehaviour {
    [Header("Settings")]
    [SerializeField] private bool useMovement = false;
    [SerializeField, Range(0f, 15f)] private float movementAmount = 5f;
    [SerializeField] private bool useRotation = true;
    [SerializeField, Range(0f, 20f)] private float rotationAmount = 4f;
    [SerializeField] private bool useColor = true;
    [SerializeField] private Color startColor, endColor;
    [SerializeField] private bool useIntensity = true;
    [SerializeField, Range(1f, 50f)] private float minIntensity, maxIntensity;
    [SerializeField, Range(0.1f, 20f)] private float animTime = 9f;
    [SerializeField, Range(0.5f, 7f)] private float animVariation = 2f;

    // Properties, fields and variables.
    private Vector3 startPosition;
    private Vector3 startRotation;

    // Components.
    private Light2D light2D;

    // Gathers references and setup.
    private void Start() {
        light2D = GetComponent<Light2D>();
        startPosition = transform.position;
        startRotation = transform.rotation.eulerAngles;

        // Set method to end tweens.
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Start animations.
        AnimateMovement();
        AnimateRotation();
        AnimateColor();
        AnimateIntensity();
    }

    /// <summary>
    /// Animates in loop a gentle movement animation.
    /// </summary>
    private void AnimateMovement() {
        if (!useMovement) return; // Return / cancel if movement animation is disabled.

        // Calculate new position.
        var newPosition = startPosition + 
            new Vector3(Random.Range(-movementAmount, movementAmount), Random.Range(-movementAmount, movementAmount), 0f);

        // Calculate animation time with random variation.
        var animDuration = Random.Range(animTime - animVariation, animTime + animVariation);

        // Animate on loop.
        transform.DOMove(newPosition, animDuration).onComplete += () => AnimateMovement();
    }

    /// <summary>
    /// Animates in loop a gentle rotation animation.
    /// </summary>
    private void AnimateRotation() {
        if(!useRotation) return; // Return / cancel if rotation animation is disabled.

        // Calculate new rotation.
        var newRotation = startRotation + 
            new Vector3(transform.rotation.eulerAngles.x, 
                        transform.rotation.eulerAngles.y,
                        Random.Range(-rotationAmount, rotationAmount));

        // Calculate animation time with random variation.
        var animDuration = Random.Range(animTime - animVariation, animTime + animVariation);
        
        // Animate on loop.
        transform.DORotate(newRotation, animDuration, RotateMode.Fast).onComplete += () => AnimateRotation();
    }

    /// <summary>
    /// Animates in lerp loop a gentle color animation.
    /// </summary>
    private void AnimateColor() {
        if (!useColor) return; // Return / cancel if color animation is disabled.

        // Calculate new intensity.
        var newColor = Color.Lerp(startColor, endColor, Random.value);

        // Calculate animation time with random variation.
        var animDuration = Random.Range(animTime - animVariation, animTime + animVariation);

        // Animate on loop.
        DOTween.To(() => light2D.color, x => light2D.color = x,
            newColor, animDuration).onComplete += () => AnimateColor();
    }

    /// <summary>
    /// Animates in loop a gentle intensity animation.
    /// </summary>
    private void AnimateIntensity() {
        if (!useIntensity) return; // Return / cancel if intensity animation is disabled.

        // Calculate new intensity.
        var newIntensity = Random.Range(minIntensity, maxIntensity);

        // Calculate animation time with random variation.
        var animDuration = Random.Range(animTime - animVariation, animTime + animVariation);

        // Animate on loop.
        DOTween.To(() => light2D.intensity, x => light2D.intensity = x,
            newIntensity, animDuration).onComplete += () => AnimateIntensity();
    }

    // Stops tweens to avoid errors.
    private void OnSceneLoaded(Scene current, LoadSceneMode mode) { 
        DOTween.Kill(this);

        // Unsubscribe.
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}

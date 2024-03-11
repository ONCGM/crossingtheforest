using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the parallax of any amount of children of this object.
/// </summary>
public class BackgroundParallax : MonoBehaviour {
    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float parallaxAmount = 0.35f;
    [SerializeField, Range(0.01f, 0.3f)] private float reductionByLayer = 0.05f;
    [SerializeField, Range(0.001f, 0.20f)] private float parallaxDampening = 0.12f;

    // Variables, Properties and Fields
    private List<Transform> children = new List<Transform>();
    private List<Vector3> childrenStartPosition = new List<Vector3>();

    // Sets up the amount of layers needed.
    private void Start() {
        // Find all children and save them and their initial position to a list.
        for (int i = 0; i < this.transform.childCount; i++) {
            children.Add(this.transform.GetChild(i));
            childrenStartPosition.Add(children[i].transform.position);
        }
    }
    
    // Update the parallax position after the main game update.
    private void LateUpdate() {
        ApplyParallax();
    }

    /// <summary>
    /// Applies parallax to all layers / children of this object on the X axis.
    /// </summary>
    private void ApplyParallax() {
        // Loops throught child objects and calculates their respective positions.
        for (int i = 0; i < children.Count; i++) {
            children[i].position =
                GetNewPosition(CalculateParallaxAmount(i), childrenStartPosition[i]);
        }
    }

    /// <summary>
    /// Calculates a new position for the layer.
    /// </summary>
    /// <param name="parallax"> Parallax effect amount. </param>
    /// <param name="oldPosition"> Starting position for reference. </param>
    /// <returns> New Vector3 with the desired position. </returns>
    private Vector3 GetNewPosition(float parallax, Vector3 oldPosition) =>
        new Vector3(oldPosition.x + parallax, oldPosition.y, oldPosition.z);

    /// <summary>
    /// Calculates how much parallax to apply. Reduces it every child.
    /// </summary>
    private float CalculateParallaxAmount(int index) {
        return (Input.mousePosition.x - (Screen.width * 0.5f)) * 
            Mathf.Clamp(parallaxAmount - reductionByLayer * index, 0f, 250f) * parallaxDampening;
    }
}

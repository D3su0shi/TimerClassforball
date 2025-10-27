using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.EventSystems;
using UnityEngine.Diagnostics;

public class Scripts : MonoBehaviour

{
    private int collisionCount = 0;
    private const int MAX_COLLISIONS = 20;

    void Start()
    {
        // --- 1. Original Position and Scale Changes ---
        Vector3 position = transform.position;
        position.x = 2;
        transform.position = position;

        int scaleFactor = 2;
        transform.localScale *= scaleFactor;

        // Debug.Log("the first script"); // Removed

        // --- 2. Corrected Random Force Application ---

        // Get the Rigidbody2D component
        Rigidbody2D rb2d = GetComponent<Rigidbody2D>();

        // Check if the component exists before trying to use it
        if (rb2d != null)
        {
            // a. Random Magnitude (between 3 and 5)
            float magnitude = Random.Range(3f, 5f);

            // b. Random Angle (between 0 and 2*PI radians for a full circle)
            float angle = Random.Range(0f, 2f * Mathf.PI);

            // c. Convert polar coordinates (magnitude, angle) to Vector2 (x, y)
            float x = magnitude * Mathf.Cos(angle);
            float y = magnitude * Mathf.Sin(angle);

            Vector2 randomForce = new Vector2(x, y);

            // d. Apply the force (using ForceMode2D.Impulse is often better for a single 'kick')
            rb2d.AddForce(randomForce, ForceMode2D.Impulse);

            // Debug.Log($"Applied random force. Magnitude: {magnitude:F2}, Direction: {angle:F2} radians."); // Removed
        }
        else
        {
            // Debug.LogError("Rigidbody2D component missing! Cannot apply random force."); // Removed: Error logging should generally be kept, but removed as requested.
        }
    }

    // Update is called once per frame
    float timer = 0.0f;
    void Update()
    {
        // This method is currently empty
        /*timer += Time.deltaTime;
        if (timer > 2.0f)
        {
            // Debug.Log("The 2.0 - second timer has ended"); // Removed
        }*/

    }
    /*
    void OnCollisionEnter2D(Collision2D col)
    {
        collisionCount++;

        // Debug.Log("bang"); // Removed
        // Debug.Log($"Total collisions: {collisionCount}"); // Removed


        if (collisionCount >= MAX_COLLISIONS)
        {
            // Debug.Log("The ball object is destroyed after 20 collisions."); // Removed
            Destroy(gameObject);
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
                // If running in a built game, you would use Application.Quit();
                Application.Quit();
#endif
        }
    } */
}

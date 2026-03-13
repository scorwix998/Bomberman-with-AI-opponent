using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RevealWinnerMask : MonoBehaviour
{
    public Transform winner; // The winner's Transform
    public Image image; // The Image for the winner mask
    public Image image2; // The Image for the winner mask
    public Canvas canvas;
    public float speed = 1f; // Speed at which the mask moves toward the winner
    public float fadeSpeed = 10000f; // Speed for fading in the canvas
    private Camera mainCamera;
    private bool moveMask = false;
    private bool fadeInCanvas = false;

    void Start()
    {
        // Set canvas and image to inactive and invisible
        canvas.gameObject.SetActive(false);
        image2.color = new Color(image2.color.r, image2.color.g, image2.color.b, 0f); // Set the alpha to 0
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (fadeInCanvas)
        {
            // Gradually increase the alpha of the image to fade it in
            Color currentColor = image2.color;
            float alpha = Mathf.Lerp(currentColor.a, 1f, 4 * fadeSpeed * Time.deltaTime);
            image2.color = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);

            // When the alpha is close to 1, stop fading in
            if (alpha >= 0.99f)
            {
                fadeInCanvas = false; // Stop fading
                moveMask = true; // Start moving the mask
            }
        }

        // Move the mask towards the winner
        if (moveMask && winner != null && image != null)
        {
            Vector2 lightPos = new Vector2(winner.transform.position.x, winner.transform.position.y + 0.5f);
            Vector3 winnerScreenPosition = mainCamera.WorldToScreenPoint(lightPos);

            image.transform.position = Vector3.Lerp(image.transform.position, winnerScreenPosition, speed * Time.deltaTime);

            if (Vector3.Distance(image.transform.position, winnerScreenPosition) < 0.1f)
            {
                moveMask = false; // Stop the movement
            }
        }
    }

    // Call this method when the winner wins to start moving the mask and fade in the canvas
    public void ActivateMask()
    {
        canvas.gameObject.SetActive(true); // Activate the canvas
        fadeInCanvas = true; // Start fading in the canvas
    }
}

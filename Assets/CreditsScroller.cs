using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    public float scrollSpeed = 30f; // Speed of scrolling
    public RectTransform creditsText; // Reference to the RectTransform of the text

    void Update()
    {
        // Move the text upwards
        creditsText.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
    }
}

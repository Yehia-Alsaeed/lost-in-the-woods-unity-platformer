using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
  [SerializeField] private GameObject creditsPanel; // Reference to the credits panel
    // This function will be called when the "Start" button is clicked
    public void StartGame()
    {
        // Load the next scene (ensure the scene is added in Build Settings)
        SceneManager.LoadScene("SampleScene"); // Replace with your actual scene name
    }

    // This function will be called when the "Exit" button is clicked
    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0); // Assuming 0 is the Main Menu Scene index
    }

    public void ShowCredits()
    {
        creditsPanel.SetActive(true); // Show credits panel when called
    }

    public void HideCredits()
    {
        creditsPanel.SetActive(false); // Hide credits panel when called
    }
}

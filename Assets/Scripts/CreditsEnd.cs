using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class CreditsEnd : MonoBehaviour
{
    public string sceneAfterCredits = "MainMenu";
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            FinishCredits();
    }
    public void FinishCredits()
    {
        SceneManager.LoadScene(sceneAfterCredits);
    }
}

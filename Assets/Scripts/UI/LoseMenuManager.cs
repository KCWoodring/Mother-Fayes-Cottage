using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoseMenuManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource uiAudio;

    [SerializeField] private float delay = 0.5f;
    bool busy;

    void PlayClick()
    {
        if (uiAudio != null)
            uiAudio.Play();
    }

    public void LoadScene(string sceneName)
    {
        if (busy) return;
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    public void QuitGame()
    {
        if (busy) return;
        StartCoroutine(QuitRoutine());
    }

    IEnumerator LoadSceneRoutine(string sceneName)
    {
        busy = true;
        PlayClick();
        yield return new WaitForSecondsRealtime(delay);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator QuitRoutine()
    {
        busy = true;
        PlayClick();
        yield return new WaitForSecondsRealtime(delay);
        Application.Quit();
    }
}

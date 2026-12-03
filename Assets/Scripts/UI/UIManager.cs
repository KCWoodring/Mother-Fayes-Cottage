using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject instructionsPage;
    public Animator recipeAnimator;
    public CountdownTimer timer;
    public PuppyAttention puppyAttention;

    [Header("Audio")]
    public AudioSource uiAudio;
    public AudioClip instructionsClip;


    bool recipeShown = false;
    bool timerStarted = false;
    
    public bool InstructionsOpen => instructionsPage.activeSelf;

    void Start()
    {
        instructionsPage.SetActive(true);
    }
    public void OpenInstructions()
    {
        PlayClick();
        instructionsPage.SetActive(true);
    }

    public void CloseInstructions()
    {
        PlayClick();
        instructionsPage.SetActive(false);

        if (!recipeShown)
        {
            recipeShown = true;
            recipeAnimator.SetBool("Open", true);
        }
    }
    void PlayClick()
    {
        if (uiAudio != null && instructionsClip != null)
            uiAudio.PlayOneShot(instructionsClip);
    }
    //3D mouse clicks calls this
    public void NotifyRecipeClosed()
    {
        if (recipeShown && !timerStarted)
        {
            timerStarted = true;
            timer.StartTimer();
            puppyAttention.StartAttentionCycle();
        }
    }
}

using UnityEngine;

public class PauseController : MonoBehaviour
{
    public static bool IsGamePaused { get; private set; } = false;
    //[SerializeField] static QuestUI questText;
    //[SerializeField] static S_CleanLevelUI cleanLevelText;
    private static int lastUnpauseFrame = -1;
    public static bool CanInteractWithWorld => !IsGamePaused && Time.frameCount != lastUnpauseFrame;

    private void Awake()
    {
        IsGamePaused = false;
        lastUnpauseFrame = -1;
    }
    public static void SetPause(bool pause) 
    {
        if (IsGamePaused && !pause)
        {
            lastUnpauseFrame = Time.frameCount;
        }

        IsGamePaused = pause;
    }

    public void ExitToMainMenu() 
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }

    public void ExitToDesktop() 
    {
        Debug.Log("Exit Clicked");
        Application.Quit();
    }
}

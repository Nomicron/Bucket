using UnityEngine;
using UnityEngine.SceneManagement;

public class S_ComicController : MonoBehaviour
{
    private AsyncOperation nextScene;
    private GameObject ui;
    private GameObject game;

    [SerializeField] private string dayName;

    void Start()
    {
        // Save the references while they are still active
        ui = GameObject.Find("P_NewUI");
        game = GameObject.Find("GameController");

        if (ui != null) ui.SetActive(false);
        if (game != null) game.SetActive(false);

        // Start preloading in the background as soon as the comic starts
        nextScene = SceneManager.LoadSceneAsync(dayName);
        nextScene.allowSceneActivation = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && nextScene != null)
        {
            if (ui != null) ui.SetActive(true);
            if (game != null) game.SetActive(true);

            nextScene.allowSceneActivation = true;
            nextScene = null;
        }
    }
}

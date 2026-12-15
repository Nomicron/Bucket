using UnityEngine;
using UnityEngine.SceneManagement;

public class S_ComicController : MonoBehaviour
{
    private AsyncOperation nextScene;

    void Start()
    {
        // Start preloading in the background as soon as the comic starts
        nextScene = SceneManager.LoadSceneAsync("Day 1");
        nextScene.allowSceneActivation = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && nextScene != null)
        {
            nextScene.allowSceneActivation = true;
        }
    }
}

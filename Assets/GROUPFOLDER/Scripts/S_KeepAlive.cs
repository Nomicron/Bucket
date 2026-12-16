using UnityEngine;

// Debug hotkeys for jumping between scenes.
// No longer uses DontDestroyOnLoad: each Day scene keeps its own Player,
// GameController and P_NewUI, and SceneStateBridge carries the progress over.
public class S_KeepAlive : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            SceneStateBridge.LoadScene("Comic1");
        }
        else if (Input.GetKeyDown(KeyCode.F2))
        {
            SceneStateBridge.LoadScene("Comic2");
        }
    }
}

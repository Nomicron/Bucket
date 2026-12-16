using UnityEngine;
using UnityEngine.SceneManagement;

public class S_KeepAlive : MonoBehaviour
{
    private static S_KeepAlive instance;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            SceneManager.LoadScene("Comic1");
        }
        else if (Input.GetKeyDown(KeyCode.F2))
        {
            SceneManager.LoadScene("Comic2");
        }
    }
}

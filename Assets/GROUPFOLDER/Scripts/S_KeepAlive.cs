using UnityEngine;

public class S_KeepAlive : MonoBehaviour
{
    private static S_KeepAlive instance;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}

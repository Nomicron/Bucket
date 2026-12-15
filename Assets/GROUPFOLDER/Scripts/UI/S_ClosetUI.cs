using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ClosetUIScript : MonoBehaviour
{
    public GameObject closet;
    public GameObject UIOpenCloset;

    public bool IsClosetOpen { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsClosetOpen = false;

        closet.SetActive(false);
        UIOpenCloset.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            if (IsClosetOpen)
            {
                CloseCloset();
            }
            else if (!PauseController.IsGamePaused)
            {
                OpenCloset();
                S_UIManager.Instance.ShowClosetNotification(false);
            }
        }
    }

    public void OpenCloset()
    {
        IsClosetOpen = true;

        PauseController.SetPause(true);

        closet.SetActive(true);
        UIOpenCloset.SetActive(true);
    }

    public void CloseCloset()
    {
        IsClosetOpen = false;

        PauseController.SetPause(false);

        closet.SetActive(false);
        UIOpenCloset.SetActive(false);
    }

}

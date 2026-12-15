using System.Collections;
using UnityEngine;

public class S_UIManager : MonoBehaviour
{
    public static S_UIManager Instance { get; private set; }

    [Header("Gameplay UI")]
    [SerializeField] private GameObject questUI;
    [SerializeField] private GameObject cleanLevelUI;
    [SerializeField] private GameObject noteBookNotification;
    [SerializeField] private GameObject closetNotification;
    public bool isNotebookVisable = false;
    public bool isClosetVisable = false;

    [Header("Notification Tabs")]
    [SerializeField] private GameObject overviewNotification;
    [SerializeField] private GameObject documentNotification;
    [SerializeField] private GameObject characterNotification;
    [SerializeField] private GameObject connectionNotification;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ShowNotebookNotification(false);
        overviewNotification.gameObject.SetActive(false);
        documentNotification.gameObject.SetActive(false);
        characterNotification.gameObject.SetActive(false);
        connectionNotification.gameObject.SetActive(false);
    }

    public void ShowUI(bool show)
    {
        questUI.gameObject.SetActive(show);
        cleanLevelUI.gameObject.SetActive(show);
    }

    public void ShowNotebookNotification(bool show)
    {
        noteBookNotification.gameObject.SetActive(show);
        isNotebookVisable = show;
    }

    public void ShowClosetNotification(bool show)
    {
        closetNotification.gameObject.SetActive(show);
        isClosetVisable = show;
    }

    public void DisplayNotificationTab(NotificationChange type)
    {
        switch (type)
        {             case NotificationChange.NoConnection:
                break;
            case NotificationChange.Trust:
                characterNotification.gameObject.SetActive(true);
                break;
            case NotificationChange.Connection:
                characterNotification.gameObject.SetActive(true);
                connectionNotification.gameObject.SetActive(false);
                break;
            case NotificationChange.Clue:
                characterNotification.gameObject.SetActive(true);
                connectionNotification.gameObject.SetActive(true);
                break;
            case NotificationChange.Evidence:
                connectionNotification.gameObject.SetActive(true);
                break;
            case NotificationChange.Document:
                documentNotification.gameObject.SetActive(true);
                break;
        }
    }
    public void ShowNotificationTab(int tabnumber, bool show)
    {
        switch (tabnumber)
        {
            case 0:
                overviewNotification.gameObject.SetActive(show);
                break;
            case 1:
                documentNotification.gameObject.SetActive(show);
                break;
            case 2:
                characterNotification.gameObject.SetActive(show);
                break;
            case 3:
                connectionNotification.gameObject.SetActive(show);
                break;
            default:
                Debug.LogWarning("Invalid tab number: " + tabnumber);
                break;
        }
    }

}

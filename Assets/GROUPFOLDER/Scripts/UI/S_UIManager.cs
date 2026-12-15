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
        DontDestroyOnLoad(gameObject); // Remove this line ONLY if S_UIManager is on a child object

        ShowNotebookNotification(false);
        overviewNotification.SetActive(false);
        documentNotification.SetActive(false);
        documentNotification.SetActive(false);
        characterNotification.SetActive(false);
        connectionNotification.SetActive(false);
    }

    public void ShowUI(bool show)
    {
        questUI.SetActive(show);
        cleanLevelUI.SetActive(show);
    }

    public void ShowNotebookNotification(bool show)
    {
        noteBookNotification.SetActive(show);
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
        {
            case NotificationChange.NoConnection:
                break;
            case NotificationChange.Trust:
                characterNotification.SetActive(true);
                break;
            case NotificationChange.Connection:
                characterNotification.SetActive(true);
                connectionNotification.SetActive(false);
                break;
            case NotificationChange.Clue:
                connectionNotification.SetActive(true);
                characterNotification.SetActive(true);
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
                overviewNotification.SetActive(show);
                break;
            case 1:
                documentNotification.SetActive(show);
                break;
            case 2:
                characterNotification.SetActive(show);
                break;
            case 3:
                connectionNotification.SetActive(show);
                break;
            default:
                Debug.LogWarning("Invalid tab number: " + tabnumber);
                break;
        }
    }
}

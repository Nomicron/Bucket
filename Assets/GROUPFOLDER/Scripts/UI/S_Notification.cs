using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;

public enum NotificationChange
{
    Trust, Connection, NoConnection, Clue, Evidence, Document
}

public class S_Notification : MonoBehaviour
{
    public static S_Notification Instance;

    [SerializeField] TMP_Text notificationText;
    [SerializeField] float duration = 4f;
    float timer;

    void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        notificationText.alpha = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;

            notificationText.alpha = Mathf.Clamp01(Mathf.Min(timer, duration - timer));
        }
    }

    public void ShowNotification(NotificationChange type)
    {
        notificationText.text = GetMessage(type);
        timer = duration;
        S_AudioManager.Instance.PlaySfxClip(2);
        if (!S_UIManager.Instance.isNotebookVisable)
        {
            S_UIManager.Instance.ShowNotebookNotification(true);
        }        
        if (!S_UIManager.Instance.isClosetVisable && type == NotificationChange.Evidence)
        {
            S_UIManager.Instance.ShowClosetNotification(true);
        }
        S_UIManager.Instance.DisplayNotificationTab(type);
    }

    string GetMessage(NotificationChange type) 
    {
        switch (type) 
        {
            case NotificationChange.Trust:
                    return "Trust has changed";
            case NotificationChange.Connection:
                    return "Connection made!";
            case NotificationChange.NoConnection:
                return "Connection no bueno!";
            case NotificationChange.Clue:
                    return "You got mail!";
            case NotificationChange.Evidence:
                    return "You found something!";
            case NotificationChange.Document:
                    return "You found a document!";
            default:
                return "Nothing";
        }
    }
    //public void ChangeNotificationText(bool isTrust)
    //{
    //    if(isTrust)
    //    {
    //        notificationText.text = "Trust has changed";
    //    }
    //    else 
    //    {
    //        notificationText.text = "You've got mail!";
    //    }
    //}
}

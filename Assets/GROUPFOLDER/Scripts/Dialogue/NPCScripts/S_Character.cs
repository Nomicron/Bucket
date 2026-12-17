using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;


public class Character : MonoBehaviour, ISceneStateKey
{
    public Character character;
    SpriteRenderer spriteRenderer;

    public string name;
    public string description;
    public Sprite sprite;
    public DialogueData[] dialogueData;
    [SaveAcrossScenes] public List<string> clues = new List<string>();

    [SaveAcrossScenes] public List<string> statements = new List<string>();
    [SaveAcrossScenes] public List<string> info = new List<string>();

    [SerializeField]
    int maxTrust = 100;

    [SaveAcrossScenes]
    int currentTrust = 49;

    public string NPCName => name;
    public int CurrentTrust => currentTrust;
    public int MaxTrust => maxTrust;

    // NPCs are matched between scenes by their NPC name, not their GameObject name
    public string SceneStateKey => NPCName;

    // Event that broadcasts updates to specific NPC UI Bar
    public UnityEvent<int, int> onTrustChanged;

    public void ModifyTrust(int amount)
    {
        currentTrust = Mathf.Clamp(currentTrust + amount, 0, maxTrust);

        onTrustChanged?.Invoke(currentTrust, maxTrust);
        //S_Notification.Instance.ChangeNotificationText(true);
        S_Notification.Instance.ShowNotification(NotificationChange.Trust);
    }

    public void AddClue(string clue) 
    {
        if (clues.Contains(clue)) return;

        clues.Add(clue);
        S_Notification.Instance.ShowNotification(NotificationChange.Clue);
    }

    public void AddStatement(string a) 
    {
        if (!statements.Contains(a)) 
        {
            statements.Add(a);
            S_Notification.Instance.ShowNotification(NotificationChange.Clue);
            if (S_AudioManager.Instance != null) S_AudioManager.Instance.PlayClueMusic();
        }
    }

    public void AddInfo(string text) 
    {
        if (info.Contains(text)) 
        {
            return;
        }
        info.Add(text);
        S_Notification.Instance.ShowNotification(NotificationChange.Clue);
        if (S_AudioManager.Instance != null) S_AudioManager.Instance.PlayClueMusic();
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}


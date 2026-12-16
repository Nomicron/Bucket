using System.Collections.Generic;
using UnityEngine;

public class S_ClosetManager : MonoBehaviour
{
    public static S_ClosetManager Instance;

    [SerializeField]
    S_ClosetItem[] items;

    [SaveAcrossScenes]
    HashSet<string> unlocked = new HashSet<string>();

    // Paths (relative to this object, i.e. P_NewUI) of every evidence picture that
    // has been shown in the closet/notebook. Saved so Day 2 can show them again.
    [SaveAcrossScenes]
    List<string> shownImagePaths = new List<string>();

    private void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (S_ClosetItem item in items)
        {
            // Hide everything except items unlocked earlier (e.g. carried over from Day 1)
            item.gameObject.SetActive(unlocked.Contains(item.evidenceId));
        }

        // Re-show evidence pictures collected in an earlier scene
        foreach (string path in shownImagePaths)
        {
            Transform t = transform.Find(path);
            if (t != null)
                t.gameObject.SetActive(true);
            else
                Debug.LogWarning($"[S_ClosetManager] Couldn't find evidence picture '{path}' under {name}");
        }
    }

    // Call this instead of image.SetActive(true) when evidence is picked up
    public void ShowEvidenceImage(GameObject image)
    {
        if (image == null) return;
        image.SetActive(true);

        string path = GetPathFromHere(image.transform);
        if (path == null)
        {
            Debug.LogWarning($"[S_ClosetManager] '{image.name}' is not inside {name}, so it won't carry over to the next scene.");
            return;
        }
        if (!shownImagePaths.Contains(path))
            shownImagePaths.Add(path);
    }

    // e.g. "ClosetUI/ClosetCanvas/ClosetPanel/Knife"
    string GetPathFromHere(Transform t)
    {
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            if (t == transform) return path;
            path = t.name + "/" + path;
        }
        return null;
    }

    public bool IsUnlocked(string id) => unlocked.Contains(id);

    public void Unlock(string evidenceId)
    {
        unlocked.Add(evidenceId);
        foreach(S_ClosetItem item in items) 
        {
            if(item.evidenceId == evidenceId) 
            {
                item.gameObject.SetActive(true);
            }
        }
    }
}

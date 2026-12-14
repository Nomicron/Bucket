using UnityEngine;
using UnityEngine.InputSystem;

public class S_EscapeManager : MonoBehaviour
{
    public static S_EscapeManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private NotebookController notebook;
    [SerializeField] private DialogueScript dialogue;
    [SerializeField] private ClosetUIScript closet;
    [SerializeField] private Cleaning cleaning;
    [SerializeField] private S_SafeScript safe;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            HandleEscape();
        }
    }

    public void HandleEscape()
    {
        if (safe.isActive)
        {
            safe.Activate(false);
            return;
        }
        if (CleaningModeController.InCleaningMode)
        {
            cleaning.ExitCleaningMode();
            return;
        }
        // Exit dialogue.
        if (dialogue.startedDialogue)
        {
            dialogue.EndDialogue();
            return;
        }

        // Exit closet.
        if (closet.IsClosetOpen)
        {
            closet.CloseCloset();
            return;
        }

        // Exit tutorial.
        if (notebook.IsTutorialOpen)
        {
            notebook.CloseTutorial();
            return;
        }

        // Exit notebook.
        if (notebook.IsNotebookOpen)
        {
            notebook.CloseNoteBook();
            return;
        }

        // Prevent opening notebook in other paused modes.
        if (PauseController.IsGamePaused)
            return;

        // Open notebook during normal gameplay.
        notebook.OpenNoteBook();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}

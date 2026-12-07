using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject UINotebookOpen;

    [SerializeField]
    GameObject tutorialGUI;

    bool notebookOpen = false;
    bool tutorialOpen = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        menuCanvas.SetActive(false);
        UINotebookOpen.SetActive(false);
        tutorialGUI.SetActive(false);
    }

    private void Start()
    {
        OpenTutorial();
    }

    // Update is called once per frame
    void Update()
    {
        EscapeKey();
        ActivateTutorial();
    }

    void EscapeKey()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return;
        }

        if (tutorialOpen) 
        {
            CloseTutorial();
        }
        else if (notebookOpen) 
        {
            CloseNoteBook();
        }
        else 
        {
            OpenNoteBook();
        }
    }

    void ActivateTutorial()
    {
        if (notebookOpen) 
        {
            return;
        }

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            if (!tutorialOpen)
            {
                OpenTutorial();
            }
            else
            {
                CloseTutorial();
            }
        }
    }

    void OpenNoteBook()
    {
        S_UIManager.Instance.ShowUI(false);
        S_UIManager.Instance.ShowNotification(false);
        S_UIManager.Instance.isNotebookVisable = true;

        notebookOpen = true;

        menuCanvas.SetActive(true);
        UINotebookOpen.SetActive(true);

        UpdatePause();
    }

    void CloseNoteBook()
    {
        S_UIManager.Instance.ShowUI(true);
        S_UIManager.Instance.isNotebookVisable = false;
        notebookOpen = false;

        menuCanvas.SetActive(false);
        UINotebookOpen.SetActive(false);

        UpdatePause();
    }

    void OpenTutorial()
    {
        S_UIManager.Instance.ShowUI(false);        
        tutorialOpen = true;

        tutorialGUI.SetActive(true);

        UpdatePause();
    }

    public void CloseTutorial()
    {
        S_UIManager.Instance.ShowUI(true);
        tutorialOpen = false;

        tutorialGUI.SetActive(false);
        UpdatePause();
    }

    void UpdatePause()
    {

        if (notebookOpen == true || tutorialOpen == true) 
        {
            PauseController.SetPause(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else 
        {
            PauseController.SetPause(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }


    }
    private void LateUpdate()
    {
        if(notebookOpen || tutorialOpen) 
        {
            PauseController.SetPause(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}

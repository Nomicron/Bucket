using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class OptionManagerScript : MonoBehaviour
{
    public GameObject optionButton;
    public Transform optionParent;
    private HashSet<DialogueOption> pickedOptions = new HashSet<DialogueOption>();

    public void ShowOptions(DialogueOption[] options) 
    {
        foreach (Transform child in optionParent) 
        {
            Destroy(child.gameObject);
        }

        foreach (DialogueOption option in options) 
        {
            GameObject buttonObject = Instantiate(optionButton, optionParent);

            TextMeshProUGUI buttonText = buttonObject.GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = option.optionText;

            Button button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(() => SelectOption(option));

            if (pickedOptions.Contains(option)) 
            {
                button.image.color = Color.grey;
                buttonText.alpha = 0.5f;
            }
        }
    }

    void SelectOption(DialogueOption option) 
    {
        pickedOptions.Add(option);

        //DialogueScript dialogueScript = FindFirstObjectByType<DialogueScript>();

        //dialogueScript.StartNewDialogue(option.nextDialogue);
        DialogueScript dialogueScript =  FindFirstObjectByType<DialogueScript>();

        if (option.acceptQuest)
        {
            QuestGiver questGiver =
                dialogueScript.CurrentCharacter.GetComponent<QuestGiver>();

            if (questGiver != null)
            {
                questGiver.AcceptQuest();
            }
            else
            {
                Debug.LogWarning(
                    "Character has no QuestGiver component!"
                );
            }
        }

        //if (option.givesClue) 
        //{
        //    dialogueScript.CurrentCharacter.AddClue(option.clueText);
        //}
        if (dialogueScript.CurrentCharacter.CurrentTrust <= 50)
        {
            dialogueScript.StartNewDialogue(option.nextDialogueStandard);
        }
        else 
            dialogueScript.StartNewDialogue(option.nextDialogueTrusted);
    }
}

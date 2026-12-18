using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum SelectedWheel { first, second, third, fourth }
public class S_SafeScript : MonoBehaviour
{
    [SerializeField] private GameObject SafeUI;

    [SerializeField] private S_CombinationWheel firstCombination;
    [SerializeField] private S_CombinationWheel secondCombination;  
    [SerializeField] private S_CombinationWheel thirdCombination;
    [SerializeField] private S_CombinationWheel fourthCombination;

    [SerializeField] private MoveObject moveObject;

    private S_CombinationWheel currentCombination;
    private SelectedWheel selectedWheel;

    private List<S_CombinationWheel> combinationList = new List<S_CombinationWheel>();

    [SerializeField] private List<int> correctCombination;

    public bool isActive = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        combinationList.Clear();
        combinationList.Add(firstCombination);
        combinationList.Add(secondCombination);
        combinationList.Add(thirdCombination);
        combinationList.Add(fourthCombination);

        currentCombination = firstCombination;
        selectedWheel = SelectedWheel.first;
        SafeUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!isActive || Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            currentCombination.IncrementValue(1);
            currentCombination.UpdateValue();
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            currentCombination.IncrementValue(-1);
            currentCombination.UpdateValue();
        }
        else if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            currentCombination.selectImage.SetActive(false);
            selectedWheel--;
            WheelSelection();
            currentCombination.selectImage.SetActive(true);
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            currentCombination.selectImage.SetActive(false);
            selectedWheel++;
            WheelSelection();
            currentCombination.selectImage.SetActive(true);
        }
        else if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            TryCombination();
        }
    }
    private void WheelSelection()
    {
        switch (selectedWheel)
        {
            case SelectedWheel.first:
                currentCombination = firstCombination; 
                break;

            case SelectedWheel.second:
                currentCombination = secondCombination;
                break;

            case SelectedWheel.third:
                currentCombination = thirdCombination;
                break;

            case SelectedWheel.fourth:
                currentCombination = fourthCombination;
                break;
        }
        if (selectedWheel > SelectedWheel.fourth) 
        { selectedWheel = SelectedWheel.fourth; }

        else if (selectedWheel < SelectedWheel.first) 
        { selectedWheel = SelectedWheel.first; }
    }
    private void TryCombination()
    {
        if (combinationList[0].value != correctCombination[0])
        {
            S_AudioManager.Instance.PlaySfxClip(6);
            return;
        }
        if (combinationList[1].value != correctCombination[1])
        {
            S_AudioManager.Instance.PlaySfxClip(6);
            return;
        }
        if (combinationList[2].value != correctCombination[2])
        {
            S_AudioManager.Instance.PlaySfxClip(6);
            return;
        }
        if (combinationList[3].value != correctCombination[3])
        {
            S_AudioManager.Instance.PlaySfxClip(6);
            return;
        }

        
        KeyInventoryManager.Instance.AddKey(moveObject.requireKeyID);
        moveObject.CheckHasKey();
        //moveObject.isLocked = false;
        StartCoroutine(moveObject.DoorRoutine());
        S_AudioManager.Instance.PlaySfxClip(7);
        Activate(false);    
    }
    public void Activate(bool active)
    {
        PauseController.SetPause(active);
        SafeUI.SetActive(active);
        isActive = active;
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum SelectedWheel { first, second, third, fourth }
public class S_SafeScript : MonoBehaviour
{
    [SerializeField] private CombinationWheel firstCombination;
    [SerializeField] private CombinationWheel secondCombination;  
    [SerializeField] private CombinationWheel thirdCombination;
    [SerializeField] private CombinationWheel fourthCombination;

    private CombinationWheel currentCombination;
    private SelectedWheel selectedWheel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentCombination = firstCombination;
        selectedWheel = SelectedWheel.first;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null)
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
            selectedWheel--;
            WheelSelection();
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            selectedWheel++;
            WheelSelection();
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
}
public class CombinationWheel
{
    public int value = 0;
    public Image image;
    public TextMeshPro UItext;

    public void IncrementValue(int input)
    {
        value += input;
        if(value < 0)
        {
            value = 9;
        }
        else if (value > 9)
        {
            value = 0;
        }
    }
    public void UpdateValue()
    {
        UItext.text = value.ToString();
    }
}

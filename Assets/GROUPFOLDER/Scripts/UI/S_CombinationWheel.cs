using TMPro;
using UnityEngine;

public class S_CombinationWheel : MonoBehaviour
{
    public int value = 0;
    public GameObject selectImage;
    public TextMeshProUGUI UItext;

    public void IncrementValue(int input)
    {
        value += input;
        if (value < 0)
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

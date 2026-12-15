using UnityEngine;
using UnityEngine.InputSystem;

public class Evidence : MonoBehaviour
{
    public string evidenceName;
    [TextArea] public string description;
    public GameObject image;
    public string evidenceText;
    public bool isDocument = false;
}

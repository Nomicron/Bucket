using UnityEngine;

public class S_SafeInteract : MonoBehaviour
{  
    [SerializeField] private S_SafeScript SafeUI;
    [SerializeField] private float maxDist = 3f;
    [SerializeField] private MoveObject moveObject;

    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void OnMouseDown()
    {
        float dist = Vector3.Distance(Camera.main.transform.position, transform.position);
        if (dist <= maxDist && moveObject.isLocked)
        {
            SafeUI.Activate(true);

        }
        else
            return;
    }
}

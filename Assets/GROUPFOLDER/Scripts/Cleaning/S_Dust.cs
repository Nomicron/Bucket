using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class dustScript : ObjectiveMechanics
{
    [SerializeField] private VisualEffect dustEffect;
    [SerializeField] private float interactionDistance = 3.0f;
    [SerializeField] private float destroyDelay = 3.0f;

    [SerializeField] RayController rayController;
    [SerializeField] Camera playerCamera;

    Ray ray;

    private bool destroyed = false;

    void Start()
    {
        dustEffect.Stop();
    }

    void Update()
    {
        if (destroyed)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

            if (!ObjectiveManager.Instance.hasCleaningSupplies)
            {
                //Debug.Log("Can't clean without supplies!");
                return;
            }

            if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    ExplodeIntoDust();
                    Finish();
                }
            }
        }
    }

    void ExplodeIntoDust()
    {
        S_AudioManager.Instance.PlaySfxClip(9);
        destroyed = true;

        // Disable the object's visible mesh
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer != null)
            meshRenderer.enabled = false;

        // Disable collider so it can no longer be clicked
        Collider objectCollider = GetComponent<Collider>();

        if (objectCollider != null)
            objectCollider.enabled = false;

        // Restart and play the dust VFX
        dustEffect.Reinit();
        dustEffect.Play();

        // Remove everything after the dust has disappeared
        Destroy(gameObject, destroyDelay);
    }
}

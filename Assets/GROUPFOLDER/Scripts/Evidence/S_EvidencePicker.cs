using UnityEngine;
using UnityEngine.InputSystem;

public class S_EvidencePicker : MonoBehaviour
{
    public RayController rayController;

    private void Update()
    {
        if (PauseController.IsGamePaused) return;

        

        if (Mouse.current.leftButton.wasPressedThisFrame && rayController.TryGetHit(out RaycastHit hit) &&
            hit.collider.TryGetComponent(out Evidence evidence))
        {

            if (evidence.image == null) return;

            // Goes through the closet manager so the picture is remembered for the next scene
            if (S_ClosetManager.Instance != null)
                S_ClosetManager.Instance.ShowEvidenceImage(evidence.image);
            else
                evidence.image.SetActive(true);
            evidence.gameObject.SetActive(false);

            if (S_ClosetManager.Instance != null)
            {
                S_ClosetManager.Instance.Unlock(evidence.evidenceName);
            }

            if (S_AudioManager.Instance != null)
                S_AudioManager.Instance.PlayClueMusic();

            if (!string.IsNullOrEmpty(evidence.evidenceText) && S_Notification.Instance != null)
            {
                if (evidence.isDocument)
                {
                    S_Notification.Instance.ShowNotification(NotificationChange.Document);
                    Debug.Log("Document notification shown for: " + evidence.evidenceName);
                }
                else
                { 
                S_Notification.Instance.ShowNotification(NotificationChange.Evidence);
                }

                S_AudioManager.Instance.PlaySfxClip(8);
            }

        }
    }
}

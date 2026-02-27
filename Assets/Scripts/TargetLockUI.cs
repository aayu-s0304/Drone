using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TargetLockUI : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI targetLockedText;           // Drag your UI Text here
    public TargetingSystem targetingSystem; // Drag your TargetingSystem here

    private Transform lastLockedTarget;     // Keep track of the last locked target

    void Start()
    {
        if (targetLockedText != null)
            targetLockedText.gameObject.SetActive(false); // hide at start
    }

    void Update()
    {
        if (targetLockedText == null || targetingSystem == null)
            return;

        // -------- Show text when a new target is locked --------
        if (targetingSystem.isLocked && targetingSystem.lockedTarget != lastLockedTarget)
        {
            targetLockedText.gameObject.SetActive(true);   // show
            lastLockedTarget = targetingSystem.lockedTarget;
        }

        // -------- Hide text when target is unlocked or destroyed --------
        if (!targetingSystem.isLocked || targetingSystem.lockedTarget == null)
        {
            targetLockedText.gameObject.SetActive(false);  // hide
            lastLockedTarget = null;
        }
    }
}

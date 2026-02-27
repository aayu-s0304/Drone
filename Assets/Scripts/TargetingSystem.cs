using UnityEngine;
using UnityEngine.InputSystem;

public class TargetingSystem : MonoBehaviour
{
    [Header("Detection Settings")]
    public float detectionRange = 250f;
    public float scanStep = 0.05f;
    public float scanExtent = 0.2f;

    [Header("Target State")]
    public Transform detectedTarget;
    public Transform lockedTarget;
    public bool isLocked;

    [Header("Missile")]
    public GameObject missilePrefab;
    public Transform missileSpawn;

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (!isLocked)
        {
            DetectTarget();
            HandleLockInput();
        }
        else
        {
            TrackLockedTarget();
            HandleUnlockInput();
            HandleFireInput();
        }
    }

    // ---------------- TARGET DETECTION ----------------
    void DetectTarget()
    {
        detectedTarget = null;

        for (float x = 0.5f - scanExtent; x <= 0.5f + scanExtent; x += scanStep)
        {
            for (float y = 0.5f - scanExtent; y <= 0.5f + scanExtent; y += scanStep)
            {
                Ray ray = cam.ViewportPointToRay(new Vector3(x, y, 0));
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, detectionRange))
                {
                    Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.green);

                    if (hit.transform.CompareTag("Target"))
                    {
                        detectedTarget = hit.transform;
                        return;
                    }
                }
                else
                {
                    Debug.DrawRay(ray.origin, ray.direction * detectionRange, Color.red);
                }
            }
        }
    }

    // ---------------- LOCK / UNLOCK ----------------
    void HandleLockInput()
    {
        if (detectedTarget == null) return;

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            lockedTarget = detectedTarget;
            isLocked = true;
            Debug.Log("TARGET LOCKED: " + lockedTarget.name);
        }
    }

    void HandleUnlockInput()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            UnlockTarget();
        }
    }

    void UnlockTarget()
    {
        isLocked = false;
        lockedTarget = null;
        Debug.Log("TARGET UNLOCKED");
    }

    // ---------------- TRACKING ----------------
    void TrackLockedTarget()
    {
        if (lockedTarget == null)
        {
            UnlockTarget();
            return;
        }

        transform.LookAt(lockedTarget.position);
    }

    // ---------------- MISSILE FIRING ----------------
    void HandleFireInput()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            FireMissile();
        }
    }

    void FireMissile()
    {
        if (lockedTarget == null || missilePrefab == null || missileSpawn == null)
            return;

        GameObject missile = Instantiate(
            missilePrefab,
            missileSpawn.position,
            missileSpawn.rotation
        );

        missile.GetComponent<Missile>().SetTarget(lockedTarget);

        Debug.Log("MISSILE FIRED");

        UnlockTarget(); // optional: re-lock required after firing
    }
}

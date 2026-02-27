using UnityEngine;

public class Missile : MonoBehaviour
{
    public float speed = 30f;
    public float rotateSpeed = 6f;
    public float hitDistance = 0.5f;

    Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // Direction to target
        Vector3 direction = (target.position - transform.position);

        // Rotate toward target
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            lookRotation,
            rotateSpeed * Time.deltaTime
        );

        // MOVE toward target (world space)
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Hit check (no physics dependency)
        if (direction.magnitude <= hitDistance)
        {
            Destroy(target.gameObject);
            Destroy(gameObject);
        }
    }
}
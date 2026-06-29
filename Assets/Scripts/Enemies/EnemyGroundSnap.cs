
// Keeps any enemy flush with the walkable floor every physics step.
using UnityEngine;

[DefaultExecutionOrder(150)]
public class EnemyGroundSnap : MonoBehaviour
{
    private Rigidbody rb;
    private CapsuleCollider capsule;
    private SphereCollider sphere;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        sphere = GetComponent<SphereCollider>();

        if (rb != null)
            rb.useGravity = false;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() && !GameplayStateManager.CanBossSimulate())
            return;

        if (rb == null || rb.isKinematic)
            return;

        SnapToFloor();
    }

    private void SnapToFloor()
    {
        if (TryGetFloorTargetY(out float targetY))
        {
            Vector3 pos = rb.position;
            if (pos.y > targetY + 0.005f)
            {
                pos.y = targetY;
                rb.position = pos;
            }
            else if (pos.y < targetY - 0.05f)
            {
                pos.y = targetY;
                rb.position = pos;
            }
        }

        Vector3 vel = rb.linearVelocity;
        if (Mathf.Abs(vel.y) > 0.001f)
        {
            vel.y = 0f;
            rb.linearVelocity = vel;
        }
    }

    private bool TryGetFloorTargetY(out float targetY)
    {
        targetY = rb.position.y;

        float rayOriginY = GetRayOriginOffsetY();
        Vector3 rayOrigin = rb.position + Vector3.up * rayOriginY;
        float castLength = rayOriginY + 3f;

        int enemyLayer = gameObject.layer;
        int playerLayer = LayerMask.NameToLayer("Player");
        int mask = ~((1 << enemyLayer) | (playerLayer >= 0 ? 1 << playerLayer : 0));

        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin, Vector3.down, castLength, mask, QueryTriggerInteraction.Ignore);

        float bestY = float.NegativeInfinity;
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null || hit.collider.isTrigger)
                continue;
            if (hit.normal.y < 0.85f)
                continue;
            if (!GroundUtility.IsGround(hit.collider) && hit.normal.y < 0.95f)
                continue;

            float candidateY = hit.point.y + GetPivotAboveFloor();
            if (candidateY > bestY && candidateY <= rb.position.y + 0.25f)
                bestY = candidateY;
        }

        if (bestY > float.NegativeInfinity)
        {
            targetY = bestY;
            return true;
        }

        return false;
    }

    private float GetRayOriginOffsetY()
    {
        float s = Mathf.Abs(transform.lossyScale.y);
        if (capsule != null)
            return (capsule.center.y + capsule.height * 0.5f + 0.1f) * s;
        if (sphere != null)
            return (sphere.center.y + sphere.radius + 0.1f) * s;
        return 0.6f;
    }

    private float GetPivotAboveFloor()
    {
        float s = Mathf.Abs(transform.lossyScale.y);
        if (capsule != null)
        {
            float bottomOffset = (capsule.center.y - capsule.height * 0.5f) * s;
            return -bottomOffset;
        }
        if (sphere != null)
            return (sphere.center.y + sphere.radius) * s;
        return 0f;
    }
}


// Shared wall-slide and unstuck logic for enemies and bosses.
using UnityEngine;

public static class CharacterMovementHelper
{
    private const float UnstickStep = 0.22f;
    private const float SkinWidth = 0.06f;

    public static Vector3 FlatVelocity(Vector3 velocity)
    {
        velocity.y = 0f;
        return velocity;
    }

    public static void MoveRigidbodyFlat(Rigidbody rb, Vector3 worldPosition)
    {
        if (rb == null) return;
        worldPosition.y = rb.position.y;
        rb.MovePosition(worldPosition);
    }

    public static Vector3 SlideAlongWalls(Rigidbody rb, CapsuleCollider capsule, Vector3 desiredVelocity, float deltaTime)
    {
        if (rb == null || capsule == null || desiredVelocity.sqrMagnitude < 0.0001f)
            return desiredVelocity;

        Vector3 delta = desiredVelocity * deltaTime;
        GetCapsuleWorld(capsule, out Vector3 bottom, out Vector3 top, out float radius);

        if (!CapsuleCast(bottom, top, radius, delta.normalized, out RaycastHit hit, delta.magnitude + SkinWidth))
            return desiredVelocity;

        Vector3 slide = Vector3.ProjectOnPlane(delta, hit.normal);
        slide.y = 0f;
        if (slide.sqrMagnitude < 0.0001f)
            return Vector3.zero;

        return slide / deltaTime;
    }

    public static void TryUnstick(Rigidbody rb, CapsuleCollider capsule)
    {
        if (rb == null || capsule == null || !IsStuck(capsule))
            return;

        GetCapsuleWorld(capsule, out Vector3 bottom, out Vector3 top, out float radius);
        float step = UnstickStep;

        Vector3[] directions =
        {
            rb.transform.forward,
            -rb.transform.forward,
            rb.transform.right,
            -rb.transform.right,
            (rb.transform.forward + rb.transform.right).normalized,
            (rb.transform.forward - rb.transform.right).normalized,
            (-rb.transform.forward + rb.transform.right).normalized,
            (-rb.transform.forward - rb.transform.right).normalized
        };

        foreach (Vector3 dir in directions)
        {
            Vector3 candidate = rb.position + dir * step;
            Vector3 candBottom = bottom + dir * step;
            Vector3 candTop = top + dir * step;

            if (!Physics.CheckCapsule(candBottom, candTop, radius * 0.9f, Physics.AllLayers, QueryTriggerInteraction.Ignore))
            {
                rb.MovePosition(candidate);
                rb.linearVelocity = new Vector3(rb.linearVelocity.x * 0.25f, 0f, rb.linearVelocity.z * 0.25f);
                return;
            }
        }
    }

    public static bool MoveTowardsWithCollision(Transform transform, Rigidbody rb, Vector3 target, float speed)
    {
        Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
        Vector3 toTarget = flatTarget - transform.position;
        float dist = toTarget.magnitude;
        if (dist < 0.05f)
            return true;

        Vector3 step = toTarget.normalized * Mathf.Min(speed * Time.deltaTime, dist);
        CapsuleCollider capsule = transform.GetComponent<CapsuleCollider>();
        SphereCollider sphere = capsule == null ? transform.GetComponent<SphereCollider>() : null;

        if (capsule != null)
        {
            GetCapsuleWorld(capsule, out Vector3 bottom, out Vector3 top, out float radius);
            if (Physics.CapsuleCast(bottom, top, radius * 0.92f, step.normalized, out RaycastHit hit,
                    step.magnitude + SkinWidth, Physics.AllLayers, QueryTriggerInteraction.Ignore))
            {
                Vector3 slide = Vector3.ProjectOnPlane(step, hit.normal);
                slide.y = 0f;
                if (slide.sqrMagnitude > 0.0001f)
                    step = slide.normalized * Mathf.Min(slide.magnitude, step.magnitude);
                else
                    return false;
            }
        }
        else if (sphere != null)
        {
            float radius = sphere.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
            if (Physics.SphereCast(transform.position + Vector3.up * sphere.center.y, radius * 0.92f,
                    step.normalized, out RaycastHit hit, step.magnitude + SkinWidth,
                    Physics.AllLayers, QueryTriggerInteraction.Ignore))
            {
                Vector3 slide = Vector3.ProjectOnPlane(step, hit.normal);
                slide.y = 0f;
                if (slide.sqrMagnitude > 0.0001f)
                    step = slide.normalized * Mathf.Min(slide.magnitude, step.magnitude);
                else
                    return false;
            }
        }

        Vector3 next = transform.position + step;
        if (rb != null && !rb.isKinematic)
            rb.MovePosition(next);
        else
            transform.position = next;

        return Vector3.Distance(next, flatTarget) < 0.15f;
    }

    private static bool IsStuck(CapsuleCollider capsule)
    {
        GetCapsuleWorld(capsule, out Vector3 bottom, out Vector3 top, out float radius);
        Collider[] overlaps = Physics.OverlapCapsule(bottom, top, radius * 0.92f, Physics.AllLayers, QueryTriggerInteraction.Ignore);

        int wallLayer = LayerMask.NameToLayer("Wall");
        foreach (Collider col in overlaps)
        {
            if (col == capsule || col.isTrigger)
                continue;

            if (col.CompareTag("Wall") || (wallLayer >= 0 && col.gameObject.layer == wallLayer))
                return true;
        }

        return false;
    }

    private static void GetCapsuleWorld(CapsuleCollider capsule, out Vector3 bottom, out Vector3 top, out float radius)
    {
        Transform t = capsule.transform;
        Vector3 center = t.TransformPoint(capsule.center);
        float halfHeight = Mathf.Max(capsule.height * 0.5f - capsule.radius, 0f);
        Vector3 axis = t.up * halfHeight;
        bottom = center - axis;
        top = center + axis;
        radius = capsule.radius * Mathf.Max(t.lossyScale.x, t.lossyScale.z);
    }

    private static bool CapsuleCast(Vector3 bottom, Vector3 top, float radius, Vector3 direction, out RaycastHit hit, float distance)
    {
        return Physics.CapsuleCast(bottom, top, radius * 0.92f, direction, out hit, distance,
            Physics.AllLayers, QueryTriggerInteraction.Ignore);
    }
}

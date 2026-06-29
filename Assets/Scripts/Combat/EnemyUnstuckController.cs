
// Prevents enemies and bosses from wedging into pillars and walls.
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyUnstuckController : MonoBehaviour
{
    private Rigidbody rb;
    private CapsuleCollider capsule;
    private SphereCollider sphere;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        sphere = capsule == null ? GetComponent<SphereCollider>() : null;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() && !GameplayStateManager.CanBossSimulate())
            return;

        if (capsule != null)
        {
            CharacterMovementHelper.TryUnstick(rb, capsule);
            return;
        }

        if (sphere != null && rb != null)
        {
            float radius = sphere.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
            Collider[] overlaps = Physics.OverlapSphere(
                transform.position + sphere.center, radius * 0.92f, Physics.AllLayers, QueryTriggerInteraction.Ignore);

            int wallLayer = LayerMask.NameToLayer("Wall");
            foreach (Collider col in overlaps)
            {
                if (col == sphere || col.isTrigger) continue;
                if (!col.CompareTag("Wall") && (wallLayer < 0 || col.gameObject.layer != wallLayer))
                    continue;

                Vector3 push = (transform.position - col.ClosestPoint(transform.position)).normalized;
                push.y = 0f;
                if (push.sqrMagnitude > 0.01f)
                    rb.MovePosition(rb.position + push * 0.18f);
                break;
            }
        }
    }
}

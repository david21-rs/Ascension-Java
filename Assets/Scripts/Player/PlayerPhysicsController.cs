
// Handles dash iframes, brief pass-through after hits, and unstuck recovery from walls.
using UnityEngine;

public class PlayerPhysicsController : MonoBehaviour
{
    private const float PostHitGhostTime = 0.35f;
    private const float PostDashGhostTime = 0.18f;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private PlayerMovement movement;

    private int playerLayer;
    private int enemyLayer;
    private int wallLayer;

    private float ghostThroughEnemiesUntil;
    private bool enemyCollisionIgnored;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        movement = GetComponent<PlayerMovement>();

        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");
        wallLayer = LayerMask.NameToLayer("Wall");

        if (playerLayer >= 0)
            gameObject.layer = playerLayer;

        if (rb != null)
        {
            rb.mass = 80f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }
    }

    void Update()
    {
        if (movement != null && movement.IsDashing())
            ghostThroughEnemiesUntil = Mathf.Max(ghostThroughEnemiesUntil, Time.time + PostDashGhostTime);
    }

    void FixedUpdate()
    {
        SetEnemyCollisionIgnored(ShouldGhostThroughEnemies());

        if (IsStuckInGeometry())
            TryUnstick();
    }

    public void NotifyPlayerHit()
    {
        ghostThroughEnemiesUntil = Mathf.Max(ghostThroughEnemiesUntil, Time.time + PostHitGhostTime);
    }

    private bool ShouldGhostThroughEnemies()
    {
        if (movement != null && movement.IsDashing())
            return true;

        return Time.time < ghostThroughEnemiesUntil;
    }

    private void SetEnemyCollisionIgnored(bool ignore)
    {
        if (enemyCollisionIgnored == ignore)
            return;

        enemyCollisionIgnored = ignore;
        if (playerLayer >= 0 && enemyLayer >= 0)
            Physics.IgnoreLayerCollision(playerLayer, enemyLayer, ignore);
    }

    private bool IsStuckInGeometry()
    {
        if (capsule == null)
            return false;

        GetCapsuleWorld(out Vector3 bottom, out Vector3 top, out float radius);
        Collider[] overlaps = Physics.OverlapCapsule(bottom, top, radius * 0.92f, Physics.AllLayers, QueryTriggerInteraction.Ignore);

        foreach (Collider col in overlaps)
        {
            if (col == capsule || col.isTrigger)
                continue;

            if (GroundUtility.IsGround(col))
                continue;

            if (col.CompareTag("Wall") || (wallLayer >= 0 && col.gameObject.layer == wallLayer))
                return true;

            if (col.CompareTag("Enemy") || (enemyLayer >= 0 && col.gameObject.layer == enemyLayer))
                return true;
        }

        return false;
    }

    private void TryUnstick()
    {
        if (capsule == null || rb == null)
            return;

        GetCapsuleWorld(out Vector3 bottom, out Vector3 top, out float radius);
        float step = 0.22f;

        Vector3[] directions =
        {
            transform.forward,
            -transform.forward,
            transform.right,
            -transform.right,
            (transform.forward + transform.right).normalized,
            (transform.forward - transform.right).normalized,
            (-transform.forward + transform.right).normalized,
            (-transform.forward - transform.right).normalized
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

    private void GetCapsuleWorld(out Vector3 bottom, out Vector3 top, out float radius)
    {
        Vector3 center = transform.TransformPoint(capsule.center);
        float halfHeight = Mathf.Max(capsule.height * 0.5f - capsule.radius, 0f);
        Vector3 axis = transform.up * halfHeight;
        bottom = center - axis;
        top = center + axis;
        radius = capsule.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
    }
}

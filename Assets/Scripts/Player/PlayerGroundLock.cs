
// Continuously locks the player to the walkable floor so Y cannot drift upward.
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[DefaultExecutionOrder(200)]
public class PlayerGroundLock : MonoBehaviour
{
    private Rigidbody rb;
    private CapsuleCollider capsule;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

    void OnEnable() => EnforceGroundHeight();

    void FixedUpdate() => EnforceGroundHeight();

    void LateUpdate() => EnforceGroundHeight();

    public void ForceSnapNow() => EnforceGroundHeight();

    private void EnforceGroundHeight()
    {
        if (!ShouldLockHeight()) return;

        float centerHeight = capsule != null
            ? PlayerFloorSnap.GetCapsuleCenterHeight(transform)
            : PlayerFloorSnap.DefaultHeightAboveFloor;

        float floorY = PlayerFloorSnap.ProbeFloorHeight(transform);
        float targetY = floorY + centerHeight;
        Vector3 pos = rb != null ? rb.position : transform.position;
        pos.y = targetY;
        PlayerFloorSnap.ApplyPosition(transform, pos);
    }

    private bool ShouldLockHeight()
    {
        if (GameplayStateManager.Instance == null)
            return true;

        if (GameplayStateManager.Instance.IsMainMenuActive || GameplayStateManager.Instance.IsGameOver)
            return false;

        return GameplayStateManager.Instance.IsInHub || GameplayStateManager.Instance.HasRunBegun;
    }
}

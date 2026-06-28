using System.Collections.Generic;
using UnityEngine;

// Fades walls and obstacles that sit between the camera and the player.
public class CameraWallOcclusion : MonoBehaviour
{
    [SerializeField] private float fadeSpeed = 10f;
    [SerializeField] private float targetFadeAlpha = 0.2f;
    [SerializeField] private float bodySampleRadius = 0.45f;
    [SerializeField] private float proximityFadeRadius = 3.5f;

    private readonly Dictionary<OcclusionFadeTarget, float> fadeStates = new Dictionary<OcclusionFadeTarget, float>();
    private readonly HashSet<OcclusionFadeTarget> blockingThisFrame = new HashSet<OcclusionFadeTarget>();
    private Transform player;
    private Camera sceneCamera;

    public static void EnsureOnMainCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        if (cam.GetComponent<CameraWallOcclusion>() != null) return;
        cam.gameObject.AddComponent<CameraWallOcclusion>();
    }

    void Awake()
    {
        sceneCamera = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (sceneCamera == null)
            sceneCamera = GetComponent<Camera>();
        if (sceneCamera == null) return;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
        if (player == null) return;

        blockingThisFrame.Clear();
        Vector3 camPos = sceneCamera.transform.position;
        Vector3 playerCenter = player.position + Vector3.up * 0.9f;

        SampleLine(camPos, playerCenter);
        SampleLine(camPos, playerCenter + player.right * bodySampleRadius);
        SampleLine(camPos, playerCenter - player.right * bodySampleRadius);
        SampleLine(camPos, player.position + Vector3.up * 0.25f);
        SampleLine(camPos, player.position + Vector3.up * 1.45f);

        // Proximity fade: walls within proximityFadeRadius of the player go
        // translucent so the player never gets hidden behind nearby geometry.
        foreach (OcclusionFadeTarget target in OcclusionFadeTarget.All)
        {
            if (target == null) continue;
            float dist = Vector3.Distance(player.position, target.transform.position);
            if (dist <= proximityFadeRadius)
                blockingThisFrame.Add(target);
        }

        List<OcclusionFadeTarget> keys = new List<OcclusionFadeTarget>(fadeStates.Keys);
        foreach (OcclusionFadeTarget target in keys)
        {
            if (target == null)
            {
                fadeStates.Remove(target);
                continue;
            }

            float current = fadeStates[target];
            float goal = blockingThisFrame.Contains(target) ? targetFadeAlpha : 1f;
            current = Mathf.MoveTowards(current, goal, fadeSpeed * Time.deltaTime);
            fadeStates[target] = current;
            target.SetOpacity(current);
        }

        foreach (OcclusionFadeTarget blocker in blockingThisFrame)
        {
            if (!fadeStates.ContainsKey(blocker))
            {
                fadeStates[blocker] = 1f;
                blocker.SetOpacity(1f);
            }
        }
    }

    private void SampleLine(Vector3 from, Vector3 to)
    {
        Vector3 delta = to - from;
        float distance = delta.magnitude;
        if (distance < 0.01f) return;

        RaycastHit[] hits = Physics.RaycastAll(from, delta / distance, distance, Physics.AllLayers, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null) continue;
            if (hit.collider.CompareTag("Player")) continue;

            bool occluder = hit.collider.CompareTag("Wall")
                || hit.collider.GetComponent<OcclusionFadeTarget>() != null;

            if (!occluder) continue;

            OcclusionFadeTarget fade = hit.collider.GetComponentInParent<OcclusionFadeTarget>();
            if (fade == null)
            {
                fade = hit.collider.gameObject.AddComponent<OcclusionFadeTarget>();
            }

            blockingThisFrame.Add(fade);
        }
    }
}

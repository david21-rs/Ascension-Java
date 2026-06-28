using UnityEngine;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;

public static class GameCameraSetup
{
    public static readonly Vector3 DefaultFollowOffset = new Vector3(0f, 14f, -10f);
    public const float DefaultFieldOfView = 44f;
    /// <summary>Closest zoom. Multiplier on follow offset (default camera = 1.0).</summary>
    public const float MinZoomMultiplier = 0.36f;
    /// <summary>Default gameplay view; cannot zoom out beyond this.</summary>
    public const float MaxZoomMultiplier = 1f;
    public const float CloseFieldOfView = 30f;
    private static readonly Vector3 FixedCameraEuler = new Vector3(52f, 0f, 0f);

    private static CinemachineCamera followCam;
    private static CinemachineFollow followComponent;
    private static bool cameraInitialized;
    private static float currentZoom = 1f;

    public static CinemachineFollow GetFollowComponent()
    {
        EnsureFollowCamera();
        return followComponent;
    }

    public static float GetCurrentZoom() => currentZoom;

    public static void ApplyZoom(float zoomMultiplier)
    {
        currentZoom = zoomMultiplier;
        if (followComponent == null)
            return;

        followComponent.FollowOffset = DefaultFollowOffset * zoomMultiplier;

        if (followCam != null)
        {
            float t = Mathf.InverseLerp(MinZoomMultiplier, MaxZoomMultiplier, zoomMultiplier);
            followCam.Lens.FieldOfView = Mathf.Lerp(CloseFieldOfView, DefaultFieldOfView, t);
        }
    }

    public static void EnsureFollowCamera()
    {
        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null) return;

        if (followCam == null)
        {
            followCam = Object.FindAnyObjectByType<CinemachineCamera>();
            if (followCam == null)
            {
                CreateFallbackCamera(player);
                cameraInitialized = true;
                EnsureZoomController();
                ApplyZoom(currentZoom);
                return;
            }

            followComponent = followCam.GetComponent<CinemachineFollow>();
        }

        followCam.Follow = player;
        followCam.LookAt = null;
        followCam.Priority.Value = 10;
        followCam.Prioritize();

        RemoveLookAtComponent(followCam);

        if (followComponent != null)
        {
            followComponent.TrackerSettings.BindingMode = BindingMode.WorldSpace;
            followComponent.TrackerSettings.PositionDamping = new Vector3(1.8f, 1.8f, 1.8f);

            if (!cameraInitialized)
                followComponent.FollowOffset = DefaultFollowOffset;
        }

        if (!cameraInitialized)
        {
            followCam.Lens.FieldOfView = DefaultFieldOfView;
            cameraInitialized = true;
        }

        followCam.transform.rotation = Quaternion.Euler(FixedCameraEuler);

        Camera brainCam = Camera.main;
        if (brainCam != null)
        {
            if (brainCam.GetComponent<ScreenShake>() == null)
                brainCam.gameObject.AddComponent<ScreenShake>();

            if (brainCam.GetComponent<CinemachineBrain>() == null)
                brainCam.gameObject.AddComponent<CinemachineBrain>();

            CameraWallOcclusion.EnsureOnMainCamera();
        }

        EnsureZoomController();
        ApplyZoom(currentZoom);
        SnapCameraToPlayer(player);
    }

    public static void EnsureZoomController()
    {
        if (CameraZoomController.Instance != null)
            return;

        GameObject zoomHost = GameObject.Find("CameraZoomController");
        if (zoomHost == null)
            zoomHost = new GameObject("CameraZoomController");

        if (zoomHost.GetComponent<CameraZoomController>() == null)
            zoomHost.AddComponent<CameraZoomController>();
    }

    public static void SnapCameraToPlayer(Transform player)
    {
        if (player == null) return;

        if (followCam == null)
            EnsureFollowCamera();

        if (followCam == null) return;

        Vector3 offset = followComponent != null
            ? followComponent.FollowOffset
            : DefaultFollowOffset * currentZoom;

        Vector3 desiredPos = player.position + offset;
        followCam.ForceCameraPosition(desiredPos, Quaternion.Euler(FixedCameraEuler));
    }

    private static void RemoveLookAtComponent(CinemachineCamera cam)
    {
        CinemachineHardLookAt hardLook = cam.GetComponent<CinemachineHardLookAt>();
        if (hardLook != null)
            Object.Destroy(hardLook);
    }

    private static void CreateFallbackCamera(Transform player)
    {
        GameObject camObj = new GameObject("FallbackFollowCam");
        followCam = camObj.AddComponent<CinemachineCamera>();
        followComponent = camObj.AddComponent<CinemachineFollow>();
        followComponent.TrackerSettings.BindingMode = BindingMode.WorldSpace;
        followComponent.TrackerSettings.PositionDamping = new Vector3(1.8f, 1.8f, 1.8f);
        followComponent.FollowOffset = DefaultFollowOffset;
        followCam.Follow = player;
        followCam.LookAt = null;
        followCam.Lens.FieldOfView = DefaultFieldOfView;
        followCam.Priority.Value = 10;
        followCam.transform.rotation = Quaternion.Euler(FixedCameraEuler);
        followCam.Prioritize();
    }
}

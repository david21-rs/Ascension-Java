// Scroll-wheel zoom on the follow camera within min and max bounds.
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoomController : MonoBehaviour
{
    public static CameraZoomController Instance { get; private set; }

    [SerializeField] private float minZoom = GameCameraSetup.MinZoomMultiplier;
    [SerializeField] private float maxZoom = GameCameraSetup.MaxZoomMultiplier;
    [SerializeField] private float scrollStep = 0.06f;
    [SerializeField] private float smoothTime = 0.12f;

    private float targetZoom = 1f;
    private float currentZoom = 1f;
    private float zoomVelocity;

    public float CurrentZoom => currentZoom;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    void Update()
    {
        if (!CanZoom())
            return;

        if (Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            targetZoom += scroll > 0f ? scrollStep : -scrollStep;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        if (Mathf.Abs(currentZoom - targetZoom) < 0.001f)
            return;

        currentZoom = Mathf.SmoothDamp(currentZoom, targetZoom, ref zoomVelocity, smoothTime);
        GameCameraSetup.ApplyZoom(currentZoom);
    }

    public void SetZoom(float zoom, bool immediate = false)
    {
        targetZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        if (immediate)
        {
            currentZoom = targetZoom;
            zoomVelocity = 0f;
            GameCameraSetup.ApplyZoom(currentZoom);
        }
    }

    private static bool CanZoom()
    {
        if (GameplayStateManager.Instance == null)
            return true;

        if (GameplayStateManager.Instance.IsMainMenuActive
            || GameplayStateManager.Instance.IsGameOver
            || GameplayStateManager.Instance.IsDialogueLogOpen)
            return false;

        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsPlaying)
            return false;

        if (QuizManager.Instance != null && QuizManager.Instance.IsPlaying)
            return false;

        if (JavaMinigameManager.Instance != null && JavaMinigameManager.Instance.IsPlaying)
            return false;

        return true;
    }
}

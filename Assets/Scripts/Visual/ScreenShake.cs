// Camera trauma shake triggered by heavy hits and rewards.
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance { get; private set; }

    private float trauma;
    private Vector3 restLocalPosition;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        restLocalPosition = transform.localPosition;
    }

    void LateUpdate()
    {
        if (trauma > 0f)
        {
            trauma = Mathf.Max(0f, trauma - Time.deltaTime * 2.5f);
            float shake = trauma * trauma * 0.08f;
            Vector3 jitter = Random.insideUnitSphere * shake;
            jitter.z *= 0.25f;
            transform.localPosition = restLocalPosition + jitter;
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, restLocalPosition, Time.deltaTime * 10f);
        }
    }

    public static void AddTrauma(float amount)
    {
        if (Instance != null)
            Instance.trauma = Mathf.Clamp01(Instance.trauma + amount * 0.35f);
    }
}

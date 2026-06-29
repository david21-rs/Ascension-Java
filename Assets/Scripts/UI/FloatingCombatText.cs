// Single floating text label that rises and fades out over time.
using UnityEngine;

public class FloatingCombatText : MonoBehaviour
{
    private float floatSpeed;
    private float lifetime;
    private float elapsed;

    public void Initialize(float speed, float duration)
    {
        floatSpeed = speed;
        lifetime = duration;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        if (Camera.main != null)
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);

        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}

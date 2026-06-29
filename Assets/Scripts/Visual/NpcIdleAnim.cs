// Gentle bob animation for hub NPC model roots.
using UnityEngine;

public class NpcIdleAnim : MonoBehaviour
{
    public Transform modelRoot;
    private Vector3 basePos;

    void Start()
    {
        if (modelRoot != null)
            basePos = modelRoot.localPosition;
    }

    void Update()
    {
        if (modelRoot == null) return;
        float bob = Mathf.Sin(Time.time * 1.5f) * 0.03f;
        modelRoot.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}

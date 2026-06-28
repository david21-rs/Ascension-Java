using UnityEngine;

public class BossHealthBarUpdater : MonoBehaviour
{
    void LateUpdate()
    {
        BossHealthBar.TickUpdate();
    }
}

// LateUpdate hook that refreshes the active boss health bar.
using UnityEngine;

public class BossHealthBarUpdater : MonoBehaviour
{
    void LateUpdate()
    {
        BossHealthBar.TickUpdate();
    }
}

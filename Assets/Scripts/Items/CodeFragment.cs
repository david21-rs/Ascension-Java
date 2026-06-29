// Pickup currency shard that magnets toward the player.
using UnityEngine;

public class CodeFragment : MonoBehaviour
{
    [SerializeField] private int value = 3;
    [SerializeField] private float magnetRange = 3f;
    [SerializeField] private float magnetSpeed = 8f;
    [SerializeField] private float bobAmplitude = 0.15f;

    private Transform player;
    private PlayerWallet wallet;
    private float bobPhase;
    private float baseY;

    public void Configure(int fragmentValue)
    {
        value = Mathf.Max(1, fragmentValue);
        transform.localScale = Vector3.one * (0.22f + value * 0.025f);

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
            rend.material.color = new Color(0.35f, 0.85f, 1f) + new Color(0f, value * 0.02f, 0f);
    }

    void Start()
    {
        baseY = transform.position.y;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            wallet = playerObj.GetComponent<PlayerWallet>();
        }
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        bobPhase += Time.deltaTime * 3f;
        Vector3 pos = transform.position;
        pos.y = baseY + Mathf.Sin(bobPhase) * bobAmplitude;
        transform.position = pos;

        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= magnetRange)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, magnetSpeed * Time.deltaTime);
            if (dist < 0.5f)
                Collect();
        }
    }

    private void Collect()
    {
        if (wallet != null)
            wallet.Add(value);

        CombatTextManager.Show(transform.position, $"+{value}", new Color(0.45f, 0.9f, 1f), CombatTextType.Heal);
        Destroy(gameObject);
    }
}

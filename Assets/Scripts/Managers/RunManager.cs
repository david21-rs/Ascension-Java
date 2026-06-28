using System;
using System.Collections.Generic;
using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [SerializeField] private ProceduralDungeonGenerator dungeonGenerator;
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 playerSpawnOffset = new Vector3(0f, 0f, -2f);

    private bool isRunActive;
    private bool waitingForDeathDialogue;
    private bool waitingForBoonChoice;
    private int currentFloor = 1;
    private int currentTier;
    private int totalTiers = 3; // Matches the three boss acts (GC → JVM → Java)
    private int fragmentsThisRun;
    private int killsThisRun;
    private int score;
    private readonly HashSet<string> encounteredEnemyIds = new HashSet<string>();

    public int CurrentFloor => currentFloor;
    public int CurrentTier => currentTier;
    public int TotalTiers => totalTiers;
    public int FragmentsThisRun => fragmentsThisRun;
    public int KillsThisRun => killsThisRun;
    public int Score => score;
    public bool IsRunActive => isRunActive;
    public IReadOnlyCollection<string> EncounteredEnemyIds => encounteredEnemyIds;

    public event Action<int, int, int> OnScoreChanged;

    private GameOverUI gameOverUI;
    private DialogueTriggerManager dialogueTriggers;
    private PlayerMovement playerMovement;
    private Health playerHealth;
    private PlayerWallet wallet;
    private PlayerInventory inventory;
    private GameDatabase runDatabase;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        gameOverUI = gameObject.AddComponent<GameOverUI>();
        runDatabase = GameContentFactory.CreateDefaultDatabase();
        BoonChoiceManager.Initialize(runDatabase);
    }

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        CachePlayerRefs();

        if (dungeonGenerator == null)
            dungeonGenerator = FindAnyObjectByType<ProceduralDungeonGenerator>();

        dialogueTriggers = FindAnyObjectByType<DialogueTriggerManager>();

        if (DialogueRunner.Instance != null)
            DialogueRunner.Instance.OnSequenceFinished += HandleDialogueFinished;

        EnemyEvents.OnEnemyKilled += HandleEnemyKilled;
        NotifyScoreChanged();
    }

    void OnDestroy()
    {
        EnemyEvents.OnEnemyKilled -= HandleEnemyKilled;
        if (DialogueRunner.Instance != null)
            DialogueRunner.Instance.OnSequenceFinished -= HandleDialogueFinished;
    }

    void Update()
    {
        // Death returns to hub after dialogue; no manual restart needed.
    }

    private void CachePlayerRefs()
    {
        if (player == null) return;

        playerMovement = player.GetComponent<PlayerMovement>();
        playerHealth = player.GetComponent<Health>();
        wallet = player.GetComponent<PlayerWallet>();
        inventory = player.GetComponent<PlayerInventory>();

        if (playerHealth != null)
        {
            playerHealth.OnDeath.RemoveListener(OnPlayerDied);
            playerHealth.OnDeath.AddListener(OnPlayerDied);
        }

        if (wallet != null)
        {
            wallet.OnBalanceChanged.RemoveListener(OnFragmentsChanged);
            wallet.OnBalanceChanged.AddListener(OnFragmentsChanged);
        }
    }

    public void BeginDungeonRun()
    {
        isRunActive = true;
        waitingForDeathDialogue = false;
        waitingForBoonChoice = false;
        gameOverUI.Hide();

        fragmentsThisRun = 0;
        killsThisRun = 0;
        score = 0;
        currentFloor = 1;
        currentTier = 0;
        RunBuffTracker.Reset();
        QuizRewardSystem.ResetStacks();
        encounteredEnemyIds.Clear();
        GameplayStateManager.ForceClearWorldPause();
        NotifyScoreChanged();
    }

    public void ConfigureTierRun(int tiers)
    {
        totalTiers = Mathf.Max(1, tiers);
        currentTier = 0;
    }

    public void DevSetTier(int tierIndex)
    {
        currentTier = Mathf.Clamp(tierIndex, 0, Mathf.Max(0, totalTiers - 1));
        isRunActive = true;
        waitingForDeathDialogue = false;
        waitingForBoonChoice = false;
        NotifyScoreChanged();
    }

    public void OnPlayerDied()
    {
        if (!isRunActive) return;

        isRunActive = false;
        waitingForDeathDialogue = true;
        MetaProgressSave.RecordDeath();
        RunStateCleanup.ClearCombatUI();
        GameplayStateManager.Instance?.SetGameOver(true);

        dialogueTriggers?.OnPlayerDied();
    }

    public void WinRun()
    {
        isRunActive = false;
        RunStateCleanup.ClearTransientRunState();
        CachePlayerRefs();
        if (player != null && HubManager.Instance != null)
            HubManager.Instance.EnterHub(player, fromDeath: false);
    }

    public void RecordEncounter(string enemyId)
    {
        if (!string.IsNullOrEmpty(enemyId))
            encounteredEnemyIds.Add(enemyId);
    }

    public void AddBonusScore(int amount)
    {
        score += amount;
        NotifyScoreChanged();
    }

    private void HandleEnemyKilled(GameObject enemy)
    {
        if (!isRunActive || enemy == null) return;

        string enemyId = EnemyRegistry.GetJournalId(enemy);
        if (!string.IsNullOrEmpty(enemyId))
            encounteredEnemyIds.Add(enemyId);

        killsThisRun++;
        int points = 100;

        if (enemy.GetComponent<StackOverflowEnemy>() != null) points = 150;
        else if (enemy.GetComponent<OutOfMemoryEnemy>() != null) points = 175;
        else if (enemy.GetComponent<ConcurrentModificationEnemy>() != null) points = 200;

        score += points;
        NotifyScoreChanged();
    }

    private void NotifyScoreChanged()
    {
        OnScoreChanged?.Invoke(score, killsThisRun, currentFloor);
    }

    private void HandleDialogueFinished(string triggerId)
    {
        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsReplaying)
            return;

        if (triggerId == "death" && waitingForDeathDialogue)
        {
            waitingForDeathDialogue = false;
            ReturnToHubAfterDeath();
        }
    }

    private void ReturnToHubAfterDeath()
    {
        RunStateCleanup.ClearTransientRunState();
        gameOverUI.Hide();
        CachePlayerRefs();

        if (playerHealth != null)
            playerHealth.ResetToFull();

        if (player != null && HubManager.Instance != null)
            HubManager.Instance.EnterHub(player, fromDeath: true);
    }

    public void NotifyRoomCleared(Room room)
    {
        if (ProceduralDungeonGenerator.IsBusy) return;
        if (!isRunActive || room == null || !room.IsCombatRoom) return;
        if (waitingForBoonChoice) return;

        currentFloor++;
        NotifyScoreChanged();
        dialogueTriggers?.OnRoomCleared();

        if (room.IsBossRoom)
        {
            HandleBossCleared(room);
            return;
        }

        inventory?.OnRoomEnter();
        OfferBoonAfterRoom();
    }

    private void HandleBossCleared(Room room)
    {
        currentTier = room.TierIndex + 1;
        AddBonusScore(250 + room.TierIndex * 100);
        ScreenShake.AddTrauma(0.22f);

        string bossId = room.TierIndex switch
        {
            0 => "boss_garbagecollector",
            1 => "boss_jvm",
            _ => "boss_java"
        };
        MetaProgressSave.RecordBossDefeated(bossId);

        GameObject playerObj = player != null ? player.gameObject : GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            CombatTextManager.Show(playerObj.transform.position + Vector3.up * 2.5f,
                $"Boss Defeated: Tier {room.TierIndex + 1}", new Color(1f, 0.75f, 0.25f), CombatTextType.Heal);
        }

        // Sync with dungeon generator's authoritative tier count to guard against
        // cases where ConfigureTierRun was never called (keeps totalTiers = 3 default).
        ProceduralDungeonGenerator gen = FindAnyObjectByType<ProceduralDungeonGenerator>();
        if (gen != null && gen.TotalTiers > 0)
            totalTiers = gen.TotalTiers;

        if (room.TierIndex >= totalTiers - 1)
        {
            AddBonusScore(500);
            WinRun();
            return;
        }

        OfferBoonAfterRoom();
    }

    private void OfferBoonAfterRoom()
    {
        waitingForBoonChoice = true;
        BoonChoiceManager.OfferBoonChoice(item =>
        {
            waitingForBoonChoice = false;
            if (item != null && inventory != null)
            {
                inventory.AcquireItem(item);
                CombatTextManager.Show(player != null ? player.position + Vector3.up * 2f : Vector3.zero,
                    $"Boon: {item.itemName}", GetRarityColor(item.rarity), CombatTextType.Heal);
                ScreenShake.AddTrauma(0.08f);
            }
        });
    }

    private static Color GetRarityColor(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Uncommon: return new Color(0.4f, 0.9f, 0.5f);
            case ItemRarity.Rare: return new Color(0.45f, 0.65f, 1f);
            case ItemRarity.Legendary: return new Color(1f, 0.75f, 0.25f);
            default: return Color.white;
        }
    }

    private void OnFragmentsChanged(int balance)
    {
        int gained = balance - fragmentsThisRun;
        fragmentsThisRun = balance;
        if (gained > 0)
        {
            score += gained * 25;
            MetaProgressSave.AddLifetimeFragments(gained);
            NotifyScoreChanged();
        }
    }
}

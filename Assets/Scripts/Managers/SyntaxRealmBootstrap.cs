// Auto-spawns core managers when the game scene loads.
using UnityEngine;

[DefaultExecutionOrder(-450)]
public class SyntaxRealmBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoBootstrap()
    {
        if (FindAnyObjectByType<SyntaxRealmBootstrap>() != null)
            return;

        GameObject bootstrap = new GameObject("SyntaxRealmBootstrap");
        bootstrap.AddComponent<SyntaxRealmBootstrap>();
    }

    [SerializeField] private GameObject fragmentPrefab;

    void Awake()
    {
        EnsureManager<GameplayStateManager>("GameplayStateManager");
        EnsureManager<GameFlowManager>("GameFlowManager");
        EnsureManager<CombatTextManager>("CombatTextManager");
        EnsureManager<DialogueRunner>("DialogueRunner");
        EnsureManager<DialogueTriggerManager>("DialogueTriggerManager");
        EnsureManager<CodexManager>("CodexManager");
        EnsureManager<RunManager>("RunManager");
        EnsureManager<QuizManager>("QuizManager");
        EnsureManager<HubManager>("HubManager");

        if (FindAnyObjectByType<AudioManager>() == null)
            new GameObject("AudioManager").AddComponent<AudioManager>();

        MetaProgressSave.LoadOrCreate();
        BoonChoiceManager.Initialize(GameContentFactory.CreateDefaultDatabase());

        if (FindAnyObjectByType<ScoreUI>() == null)
            new GameObject("ScoreUI").AddComponent<ScoreUI>();

        FragmentSpawner spawner = EnsureManager<FragmentSpawner>("FragmentSpawner");
        if (fragmentPrefab != null)
            spawner.ConfigurePrefab(fragmentPrefab);
        else
            CreateDefaultFragmentPrefab(spawner);

        if (FindAnyObjectByType<CodexUI>() == null)
            new GameObject("CodexUI").AddComponent<CodexUI>();

        if (FindAnyObjectByType<CurrencyUI>() == null)
            new GameObject("CurrencyUI").AddComponent<CurrencyUI>();

        if (FindAnyObjectByType<MainMenuUI>() == null)
            new GameObject("MainMenuUI").AddComponent<MainMenuUI>();

        if (FindAnyObjectByType<PauseMenuUI>() == null)
            new GameObject("PauseMenuUI").AddComponent<PauseMenuUI>();

        if (FindAnyObjectByType<DevSkipMenu>() == null)
            new GameObject("DevSkipMenu").AddComponent<DevSkipMenu>();

        if (FindAnyObjectByType<DialogueLogUI>() == null)
            new GameObject("DialogueLogUI").AddComponent<DialogueLogUI>();

        if (FindAnyObjectByType<BoonChoiceUI>() == null)
            new GameObject("BoonChoiceUI").AddComponent<BoonChoiceUI>();

        if (FindAnyObjectByType<HotkeysUI>() == null)
            new GameObject("HotkeysUI").AddComponent<HotkeysUI>();

        if (FindAnyObjectByType<BuildOverviewUI>() == null)
            new GameObject("BuildOverviewUI").AddComponent<BuildOverviewUI>();

        EnsureManager<HubUpgradeShop>("HubUpgradeShop");

        if (FindAnyObjectByType<JavaMinigameManager>() == null)
            new GameObject("JavaMinigameManager").AddComponent<JavaMinigameManager>();

        SetupCamera();
        SetupPlayer();
    }

    private void SetupCamera()
    {
        GameCameraSetup.EnsureFollowCamera();
    }

    private void CreateDefaultFragmentPrefab(FragmentSpawner spawner)
    {
        GameObject prefab = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        prefab.name = "CodeFragmentPrefab";
        prefab.transform.localScale = Vector3.one * 0.25f;
        prefab.GetComponent<Renderer>().material.color = new Color(0.4f, 0.85f, 1f);
        Destroy(prefab.GetComponent<Collider>());
        SphereCollider col = prefab.AddComponent<SphereCollider>();
        col.isTrigger = true;
        prefab.AddComponent<CodeFragment>();
        prefab.SetActive(false);
        spawner.ConfigurePrefab(prefab);
    }

    private void SetupPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        if (player.GetComponent<PlayerWallet>() == null)
            player.AddComponent<PlayerWallet>();

        if (player.GetComponent<PlayerPhysicsController>() == null)
            player.AddComponent<PlayerPhysicsController>();

        if (player.GetComponent<PlayerGroundLock>() == null)
            player.AddComponent<PlayerGroundLock>();

        if (player.GetComponent<PlayerInventory>() == null)
            player.AddComponent<PlayerInventory>();

        if (player.GetComponent<PlayerInputProvider>() == null)
            player.AddComponent<PlayerInputProvider>();

        WeaponController weaponController = player.GetComponent<WeaponController>();
        if (weaponController == null)
            weaponController = player.AddComponent<WeaponController>();

        PlayerVisualBuilder.Build(player);

        Transform builtModel = player.transform.Find("PlayerModel");
        if (builtModel != null)
            PlayerVisualBuilder.FixRigHierarchy(builtModel);

        WeaponData scythe = GameContentFactory.CreateScytheWeapon();
        WeaponData sword = GameContentFactory.CreateSwordWeapon();
        WeaponData bow = GameContentFactory.CreateBowWeapon();
        WeaponData hammer = GameContentFactory.CreateHammerWeapon();
        WeaponData volatileEdge = GameContentFactory.CreateVolatileEdgeWeapon();
        scythe.weaponPrefab = GameContentFactory.CreateScytheModel();
        sword.weaponPrefab = GameContentFactory.CreateSwordModel();
        bow.weaponPrefab = GameContentFactory.CreateBowModel();
        hammer.weaponPrefab = GameContentFactory.CreateHammerModel();
        volatileEdge.weaponPrefab = GameContentFactory.CreateVolatileEdgeModel();

        var weapons = new System.Collections.Generic.List<WeaponData> { scythe, sword, bow, hammer, volatileEdge };

        Transform mount = player.transform.Find("PlayerModel/AnimPivot/Arm_R/WeaponMount");
        if (mount == null)
        {
            foreach (Transform child in player.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "WeaponMount")
                {
                    mount = child;
                    break;
                }
            }
        }

        weaponController.Initialize(mount, scythe, weapons);

        HealthBarUI legacyHud = FindAnyObjectByType<HealthBarUI>();
        if (legacyHud != null)
            legacyHud.gameObject.SetActive(false);
    }

    private static T EnsureManager<T>(string objectName) where T : Component
    {
        T existing = FindAnyObjectByType<T>();
        if (existing != null) return existing;

        GameObject obj = new GameObject(objectName);
        return obj.AddComponent<T>();
    }
}

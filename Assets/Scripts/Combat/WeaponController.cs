// Player weapon switching, combos, and right-click cast abilities.
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class WeaponController : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private WeaponData currentWeapon;
    [SerializeField] private Transform weaponMount;
    [SerializeField] private List<WeaponData> unlockedWeapons = new List<WeaponData>();
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float attackDelay = 0.15f;

    private GameObject currentWeaponObject;
    private int currentWeaponIndex;
    private int comboCounter;
    private float comboResetTime;
    private float lastAttackTime;
    private float castCooldownRemaining;
    private bool isAttacking;
    private bool isCasting;

    private PlayerMovement movement;
    private PlayerProceduralAnim animScript;
    private PlayerInventory inventory;
    private List<WeaponData> allWeaponDefinitions = new List<WeaponData>();

    public WeaponData CurrentWeapon => currentWeapon;
    public bool IsAttacking => isAttacking;
    public float CastCooldownPercent => currentWeapon != null && currentWeapon.castCooldown > 0f
        ? 1f - Mathf.Clamp01(castCooldownRemaining / currentWeapon.castCooldown)
        : 1f;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        animScript = GetComponent<PlayerProceduralAnim>();
        inventory = GetComponent<PlayerInventory>();

        if (enemyLayer.value == 0)
            enemyLayer = LayerMask.GetMask("Enemy");
    }

    void Start()
    {
        ApplySavedLoadout();
    }

    public void Initialize(Transform mount, WeaponData startingWeapon, List<WeaponData> weapons)
    {
        allWeaponDefinitions = weapons != null ? new List<WeaponData>(weapons) : new List<WeaponData>();
        BindWeaponMount(mount);
        ApplySavedLoadout();
    }

    public void BindWeaponMount(Transform mount)
    {
        if (mount == null) return;

        weaponMount = mount;
        weaponMount.gameObject.SetActive(true);

        if (animScript == null)
            animScript = GetComponent<PlayerProceduralAnim>();
        animScript?.SyncWeaponMount(mount);
        animScript?.RefreshRig();

        if (currentWeapon != null && (currentWeaponObject == null || currentWeaponObject.transform.parent != weaponMount))
            EquipWeapon(currentWeapon);
    }

    public void RefreshEquippedVisual()
    {
        if (currentWeapon != null)
            EquipWeapon(currentWeapon);
        else
            ApplySavedLoadout();
    }

    public void ApplySavedLoadout()
    {
        EnsureWeaponCatalog();
        RebuildUnlockedWeaponList();
        if (unlockedWeapons.Count == 0) return;

        string savedId = MetaProgressSave.GetSelectedWeaponId();
        currentWeaponIndex = 0;
        for (int i = 0; i < unlockedWeapons.Count; i++)
        {
            if (unlockedWeapons[i] != null && unlockedWeapons[i].weaponId == savedId)
            {
                currentWeaponIndex = i;
                break;
            }
        }

        EquipWeapon(unlockedWeapons[currentWeaponIndex]);
    }

    private void RebuildUnlockedWeaponList()
    {
        unlockedWeapons.Clear();
        foreach (WeaponData weapon in allWeaponDefinitions)
        {
            if (weapon != null && MetaProgressSave.IsWeaponUnlocked(weapon.weaponId))
                unlockedWeapons.Add(weapon);
        }
    }

    private void EnsureWeaponCatalog()
    {
        if (allWeaponDefinitions.Count > 0) return;

        allWeaponDefinitions = new List<WeaponData>
        {
            GameContentFactory.CreateScytheWeapon(),
            GameContentFactory.CreateSwordWeapon(),
            GameContentFactory.CreateBowWeapon(),
            GameContentFactory.CreateHammerWeapon(),
            GameContentFactory.CreateVolatileEdgeWeapon()
        };
    }

    void Update()
    {
        if (castCooldownRemaining > 0f)
            castCooldownRemaining -= Time.deltaTime;

        if (Time.time > comboResetTime && comboCounter > 0)
            comboCounter = 0;

        if (Keyboard.current != null && Keyboard.current.yKey.wasPressedThisFrame
            && GameplayStateManager.CanControlPlayer())
        {
            SwitchWeapon();
        }
    }

    public void SetUnlockedWeapons(List<WeaponData> weapons)
    {
        allWeaponDefinitions = weapons != null ? new List<WeaponData>(weapons) : new List<WeaponData>();
        ApplySavedLoadout();
    }

    public void EquipWeapon(WeaponData weapon)
    {
        if (weapon == null) return;

        if (currentWeaponObject != null)
            Destroy(currentWeaponObject);

        currentWeapon = weapon;

        if (weapon.weaponPrefab != null && weaponMount != null)
        {
            currentWeaponObject = Instantiate(weapon.weaponPrefab, weaponMount);
            currentWeaponObject.transform.localScale = Vector3.one * GetWeaponVisualScale(weapon.weaponId);
            currentWeaponObject.SetActive(true);
            AlignWeaponToGrip(currentWeaponObject.transform);
            SetWeaponRenderersVisible(true);
        }

        comboCounter = 0;
        isAttacking = false;
        isCasting = false;
    }

    public void SwitchWeapon()
    {
        RebuildUnlockedWeaponList();
        if (unlockedWeapons.Count <= 1) return;

        currentWeaponIndex = (currentWeaponIndex + 1) % unlockedWeapons.Count;
        EquipWeapon(unlockedWeapons[currentWeaponIndex]);
        MetaProgressSave.SetSelectedWeaponId(unlockedWeapons[currentWeaponIndex].weaponId);

        CombatTextManager.Show(transform.position + Vector3.up * 2f,
            $"Equipped {currentWeapon.weaponName}", Color.cyan, CombatTextType.Heal);
    }

    public bool CanAttack()
    {
        if (!GameplayStateManager.CanControlPlayer()) return false;
        if (currentWeapon == null || isAttacking || isCasting) return false;
        if (movement != null && movement.IsStunned) return false;
        return Time.time >= lastAttackTime + currentWeapon.GetAttackCooldown();
    }

    public bool CanCast()
    {
        if (!GameplayStateManager.CanControlPlayer()) return false;
        if (currentWeapon == null || isAttacking || isCasting) return false;
        if (movement != null && movement.IsStunned) return false;
        return castCooldownRemaining <= 0f;
    }

    public void Attack()
    {
        if (!CanAttack()) return;

        isAttacking = true;
        lastAttackTime = Time.time;
        PlayerWeaponTracker.RecordWeaponUse(currentWeapon);

        if (currentWeapon.firesProjectiles || currentWeapon.attackStyle == WeaponAttackStyle.Ranged)
            AudioManager.Instance?.PlayGunshot();
        else
            AudioManager.Instance?.PlayMeleeSwing();

        if (currentWeapon.canCombo)
        {
            comboResetTime = Time.time + currentWeapon.comboWindow;
        }

        int attackCombo = comboCounter;
        if (currentWeapon.canCombo)
            comboCounter = (comboCounter + 1) % currentWeapon.comboLength;

        if (animScript == null)
            animScript = GetComponent<PlayerProceduralAnim>();
        if (animScript != null)
            animScript.TriggerAttack(currentWeapon, attackCombo);

        if (currentWeapon.firesProjectiles || currentWeapon.attackStyle == WeaponAttackStyle.Ranged)
        {
            float hitDelay = attackDelay;
            Invoke(nameof(FireProjectile), hitDelay);
            Invoke(nameof(EndAttack), 0.35f);
            return;
        }

        float meleeHitDelay = currentWeapon.attackStyle == WeaponAttackStyle.Thrust ? attackDelay * 0.7f : attackDelay;
        Invoke(nameof(PerformHitDetection), meleeHitDelay);
        float attackAnimTime = currentWeapon.weaponId == "sword" ? 0.42f
            : currentWeapon.weaponId == "scythe" ? 0.48f
            : currentWeapon.canCombo ? 0.4f : 0.5f;
        Invoke(nameof(EndAttack), attackAnimTime);
    }

    public void PerformCast() => PerformHeavyAttack();

    public void PerformHeavyAttack()
    {
        if (!CanCast()) return;

        isCasting = true;
        castCooldownRemaining = currentWeapon.castCooldown;

        if (animScript == null)
            animScript = GetComponent<PlayerProceduralAnim>();
        if (animScript != null)
            animScript.TriggerHeavyAttack(currentWeapon);

        CombatTextManager.ShowAttackName(transform.position + Vector3.up * 2.2f, currentWeapon.castName);
        AttackTelegraph.Show(transform.position, currentWeapon.castRange, 0.45f, currentWeapon.castColor);

        switch (currentWeapon.castType)
        {
            case WeaponCastType.ForwardDash:
                StartCoroutine(CastForwardDash());
                break;
            case WeaponCastType.GroundSlam:
                StartCoroutine(CastGroundSlam());
                break;
            case WeaponCastType.ArcWave:
                StartCoroutine(CastArcWave());
                break;
            default:
                StartCoroutine(CastSpinAoe());
                break;
        }
    }

    private void FireProjectile()
    {
        if (movement == null || currentWeapon == null) return;

        Vector3 direction = movement.GetAimDirection();
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;

        bool isBow = currentWeapon.weaponId == "bow";
        GameObject projectileObj = isBow ? CreateBowArrow() : CreateDefaultProjectile();
        Vector3 spawnPos = GetProjectileSpawnPosition(direction);
        projectileObj.transform.position = spawnPos;
        if (direction.sqrMagnitude > 0.01f)
            projectileObj.transform.rotation = Quaternion.LookRotation(direction);

        Projectile projectile = projectileObj.GetComponent<Projectile>();
        float damage = currentWeapon.damage;
        if (inventory != null)
            damage = inventory.ModifyOutgoingDamage(damage);
        damage *= GameSettings.OutgoingDamageMultiplier * MetaProgressSave.GetDamageMultiplier() * RunBuffTracker.DamageMultiplier;
        projectile.Initialize(direction, damage);
        projectile.SetSpeed(currentWeapon.projectileSpeed);

        if (isBow)
            projectile.ConfigurePiercing(4);
    }

    private static GameObject CreateDefaultProjectile()
    {
        GameObject projectileObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectileObj.name = "PlayerProjectile";
        projectileObj.transform.localScale = Vector3.one * 0.22f;
        Object.Destroy(projectileObj.GetComponent<Collider>());
        SphereCollider col = projectileObj.AddComponent<SphereCollider>();
        col.isTrigger = true;
        projectileObj.AddComponent<Projectile>();
        return projectileObj;
    }

    private GameObject CreateBowArrow()
    {
        GameObject arrow = new GameObject("BowArrow");
        arrow.transform.localScale = Vector3.one;

        GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shaft.name = "Shaft";
        shaft.transform.SetParent(arrow.transform, false);
        shaft.transform.localScale = new Vector3(0.04f, 0.28f, 0.04f);
        shaft.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Object.Destroy(shaft.GetComponent<Collider>());
        shaft.GetComponent<Renderer>().material.color = new Color(0.55f, 0.38f, 0.2f);

        GameObject tip = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tip.name = "Tip";
        tip.transform.SetParent(arrow.transform, false);
        tip.transform.localScale = new Vector3(0.06f, 0.06f, 0.14f);
        tip.transform.localPosition = new Vector3(0f, 0f, 0.34f);
        Object.Destroy(tip.GetComponent<Collider>());
        tip.GetComponent<Renderer>().material.color = new Color(0.75f, 0.78f, 0.85f);

        GameObject fletching = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fletching.name = "Fletching";
        fletching.transform.SetParent(arrow.transform, false);
        fletching.transform.localScale = new Vector3(0.1f, 0.02f, 0.08f);
        fletching.transform.localPosition = new Vector3(0f, 0f, -0.28f);
        Object.Destroy(fletching.GetComponent<Collider>());
        fletching.GetComponent<Renderer>().material.color = new Color(0.35f, 0.85f, 0.55f);

        CapsuleCollider col = arrow.AddComponent<CapsuleCollider>();
        col.isTrigger = true;
        col.direction = 2;
        col.radius = 0.06f;
        col.height = 0.7f;
        col.center = new Vector3(0f, 0f, 0.05f);

        arrow.AddComponent<Projectile>();
        return arrow;
    }

    private IEnumerator CastSpinAoe()
    {
        yield return new WaitForSeconds(0.58f);
        ApplyCastDamage(transform.position, currentWeapon.castRange, 360f, currentWeapon.castDamage);
        ScreenShake.AddTrauma(0.18f);
        isCasting = false;
    }

    private IEnumerator CastForwardDash()
    {
        yield return new WaitForSeconds(0.12f);
        Vector3 direction = movement != null ? movement.GetAimDirection() : transform.forward;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;

        Vector3 start = transform.position;
        float dashDistance = currentWeapon.castRange * 1.2f;
        float elapsed = 0f;
        const float dashTime = 0.18f;
        Rigidbody rb = GetComponent<Rigidbody>();

        while (elapsed < dashTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dashTime;
            Vector3 next = Vector3.Lerp(start, start + direction * dashDistance, t);
            if (rb != null)
                rb.MovePosition(next);
            else
                transform.position = next;
            yield return null;
        }

        PlayerFloorSnap.Snap(transform);
        GetComponent<PlayerGroundLock>()?.ForceSnapNow();

        ApplyCastDamage(transform.position + direction * 0.5f, currentWeapon.castRange * 0.55f, 70f, currentWeapon.castDamage);
        ScreenShake.AddTrauma(0.25f);
        yield return new WaitForSeconds(0.15f);
        isCasting = false;
    }

    private IEnumerator CastGroundSlam()
    {
        yield return new WaitForSeconds(0.42f);
        ApplyCastDamage(transform.position, currentWeapon.castRange * 1.1f, 360f, currentWeapon.castDamage * 1.15f);
        ScreenShake.AddTrauma(0.3f);
        isCasting = false;
    }

    private IEnumerator CastArcWave()
    {
        yield return new WaitForSeconds(0.38f);
        Vector3 direction = movement != null ? movement.GetAimDirection() : transform.forward;
        ApplyCastDamage(transform.position + direction * (currentWeapon.castRange * 0.5f),
            currentWeapon.castRange, 140f, currentWeapon.castDamage, direction);
        ScreenShake.AddTrauma(0.2f);
        yield return new WaitForSeconds(0.12f);
        isCasting = false;
    }

    private void ApplyCastDamage(Vector3 center, float radius, float angle, float damage, Vector3? facingOverride = null)
    {
        Vector3 direction = facingOverride ?? (movement != null ? movement.GetAimDirection() : transform.forward);
        float finalDamage = damage;
        if (inventory != null)
            finalDamage = inventory.ModifyOutgoingDamage(finalDamage);
        finalDamage *= GameSettings.OutgoingDamageMultiplier * MetaProgressSave.GetDamageMultiplier();

        Collider[] hits = CombatHitUtility.OverlapEnemies(center, radius, enemyLayer);
        HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

        foreach (Collider hit in hits)
        {
            if (angle < 359f)
            {
                Vector3 toTarget = (hit.transform.position - transform.position).normalized;
                if (Vector3.Angle(direction, toTarget) > angle * 0.5f)
                    continue;
            }

            IDamageable target = ResolveDamageTarget(hit);
            if (target == null || hitTargets.Contains(target)) continue;

            target.TakeDamage(finalDamage);
            hitTargets.Add(target);
            CombatTextManager.ShowDamage(hit.transform.position, finalDamage);
            CombatTextManager.Show(hit.transform.position + Vector3.up, currentWeapon.castName, currentWeapon.castColor, CombatTextType.EnemyAttack);

            if (inventory != null)
                inventory.OnHit(target, hit.transform.position);
        }
    }

    private void PerformHitDetection()
    {
        if (currentWeapon == null || movement == null) return;

        Vector3 origin = transform.position + Vector3.up * 0.75f;
        Vector3 direction = movement.GetAimDirection();
        float damage = currentWeapon.damage;

        if (currentWeapon.canCombo && comboCounter > 0)
            damage *= 1f + comboCounter * (currentWeapon.comboDamageMultiplier - 1f) * 0.5f;

        if (currentWeapon.attackStyle == WeaponAttackStyle.Thrust)
            damage *= 1.35f;

        if (inventory != null)
            damage = inventory.ModifyOutgoingDamage(damage);

        damage *= GameSettings.OutgoingDamageMultiplier * MetaProgressSave.GetDamageMultiplier() * RunBuffTracker.DamageMultiplier;

        bool extendedReach = inventory != null && inventory.HasExtendedReach();
        float range = currentWeapon.attackRange * (extendedReach ? 1.35f : 1f);

        if (currentWeapon.attackStyle == WeaponAttackStyle.Thrust)
            range *= 1.25f;

        float searchRadius = currentWeapon.attackStyle == WeaponAttackStyle.Sweep
            ? range * 0.65f
            : range * 0.45f;

        Vector3 center = origin + direction * (range * 0.55f);
        Collider[] hits = CombatHitUtility.OverlapEnemies(center, searchRadius, enemyLayer);
        HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();
        int targetsHit = 0;

        foreach (Collider hit in hits)
        {
            Vector3 toTarget = (hit.transform.position - transform.position).normalized;
            float angleLimit = currentWeapon.attackAngle * 0.5f;
            if (Vector3.Angle(direction, toTarget) > angleLimit)
                continue;

            IDamageable target = ResolveDamageTarget(hit);
            if (target == null || hitTargets.Contains(target)) continue;

            target.TakeDamage(damage);
            hitTargets.Add(target);
            targetsHit++;
            CombatTextManager.ShowDamage(hit.transform.position, damage);

            if (inventory != null)
                inventory.OnHit(target, hit.transform.position);

            Rigidbody enemyRb = hit.GetComponentInParent<Rigidbody>();
            if (enemyRb != null && !enemyRb.isKinematic)
            {
                Vector3 knockback = toTarget;
                knockback.y = 0f;
                float knockMult = currentWeapon.attackStyle == WeaponAttackStyle.Crush ? 1.5f : 1f;
                enemyRb.AddForce(knockback * currentWeapon.knockbackForce * knockMult, ForceMode.Impulse);
            }

            if (currentWeapon.hitEffectPrefab != null)
                Instantiate(currentWeapon.hitEffectPrefab, hit.transform.position, Quaternion.identity);

            if (targetsHit >= currentWeapon.maxTargets)
                break;
        }
    }

    private void EndAttack() => isAttacking = false;

    private static void AlignWeaponToGrip(Transform weaponRoot)
    {
        if (weaponRoot == null) return;

        Transform grip = weaponRoot.Find("Grip");
        if (grip != null)
        {
            weaponRoot.localPosition = -grip.localPosition;
            weaponRoot.localRotation = Quaternion.Inverse(grip.localRotation);
            return;
        }

        weaponRoot.localPosition = Vector3.zero;
        weaponRoot.localRotation = Quaternion.identity;
    }

    private Vector3 GetProjectileSpawnPosition(Vector3 direction)
    {
        if (currentWeaponObject != null)
        {
            Transform muzzle = currentWeaponObject.transform.Find("Muzzle");
            if (muzzle != null)
                return muzzle.position;
        }

        if (weaponMount != null)
            return weaponMount.position + direction * 0.15f;

        return transform.position + Vector3.up * 0.85f + direction * 0.6f;
    }

    private static IDamageable ResolveDamageTarget(Collider hit) => CombatHitUtility.ResolveDamageTarget(hit);

    private void SetWeaponRenderersVisible(bool visible)
    {
        if (currentWeaponObject == null) return;
        foreach (Renderer renderer in currentWeaponObject.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = visible;
    }

    public static float GetSidearmVisualScale() => GetWeaponVisualScale("bow");

    private static float GetWeaponVisualScale(string weaponId)
    {
        return weaponId switch
        {
            "scythe" => 7.6f,
            "sword" => 7.2f,
            "hammer" => 7f,
            "bow" => 6.4f,
            "volatile_edge" => 6.8f,
            _ => 7f
        };
    }
}

// Procedural run, attack, and hit animations for the player rig.

using UnityEngine;
using System.Collections;

public class PlayerProceduralAnim : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform facingRoot;
    [SerializeField] private Transform animPivot;
    [SerializeField] private Transform weaponMount;
    [SerializeField] private Transform gunModel;

    [Header("Run Animation")]
    [SerializeField] private float runBobSpeed = 14f;
    [SerializeField] private float runBobAmount = 0.1f;
    [SerializeField] private float runWobble = 4f;
    [SerializeField] private float runTilt = 12f;
    [SerializeField] private float sprintLegSwing = 18f;
    [SerializeField] private float walkLegSwing = 12f;
    [SerializeField] private float armSwingScale = 0.55f;

    [Header("Idle Animation")]
    [SerializeField] private float idleBreatheSpeed = 2f;
    [SerializeField] private float idleBreatheAmount = 0.04f;

    [Header("Melee Animation")]
    [SerializeField] private float meleeWindUp = -35f;
    [SerializeField] private float meleeSlam = 55f;
    [SerializeField] private float comboSideTilt = 8f;

    private Transform legLeft;
    private Transform legRight;
    private Transform armLeft;
    private Transform armRight;

    private Vector3 defaultPivotScale;
    private Vector3 defaultPivotPos;
    private Quaternion defaultWeaponRot;
    private Vector3 defaultWeaponPos;
    private Vector3 defaultGunPos;
    private Quaternion defaultGunRot;
    private Quaternion defaultLegLeftRot;
    private Quaternion defaultLegRightRot;
    private Quaternion defaultArmLeftRot;
    private Quaternion defaultArmRightRot;

    private bool isDoingAction;
    private Coroutine activeActionRoutine;
    private WeaponAttackTrail weaponTrail;
    private float currentTilt;
    private float currentWobble;
    private float currentBob;
    private float tiltVelocity, wobbleVelocity, bobVelocity;

    public bool IsDoingAction => isDoingAction;

    void Start()
    {
        Transform model = transform.Find("PlayerModel");
        if (model != null)
            PlayerVisualBuilder.FixRigHierarchy(model);
        ResolveRigReferences();
    }

    void LateUpdate()
    {
        KeepLegsUpright();
    }

    private void KeepLegsUpright()
    {
        if (legLeft != null)
        {
            Vector3 euler = legLeft.localEulerAngles;
            legLeft.localRotation = Quaternion.Euler(euler.x, 0f, 0f);
        }

        if (legRight != null)
        {
            Vector3 euler = legRight.localEulerAngles;
            legRight.localRotation = Quaternion.Euler(euler.x, 0f, 0f);
        }
    }

    public void SetModelTransform(Transform model)
    {
        facingRoot = model;
        animPivot = model != null ? model.Find("AnimPivot") ?? model : null;
        ResolveRigReferences();
    }

    public void SetActionReferences(Transform mount, Transform gun)
    {
        weaponMount = mount;
        gunModel = gun;
        ResolveRigReferences();
    }

    public void SyncWeaponMount(Transform mount)
    {
        if (mount == null) return;
        weaponMount = mount;
        ResolveRigReferences();
    }

    public void RefreshRig() => ResolveRigReferences();

    private void ResolveRigReferences()
    {
        if (facingRoot == null)
        {
            Transform built = transform.Find("PlayerModel");
            if (built != null) facingRoot = built;
        }

        if (animPivot == null && facingRoot != null)
            animPivot = facingRoot.Find("AnimPivot") ?? facingRoot;

        if (facingRoot != null)
        {
            if (legLeft == null) legLeft = facingRoot.Find("Leg_L");
            if (legRight == null) legRight = facingRoot.Find("Leg_R");
        }

        if (animPivot != null)
        {
            if (legLeft == null) legLeft = animPivot.Find("Leg_L");
            if (legRight == null) legRight = animPivot.Find("Leg_R");
            if (armLeft == null) armLeft = animPivot.Find("Arm_L");
            if (armRight == null) armRight = animPivot.Find("Arm_R");
        }

        if (weaponMount == null)
        {
            if (armRight != null)
                weaponMount = armRight.Find("WeaponMount");
            if (weaponMount == null)
                weaponMount = transform.Find("PlayerModel/AnimPivot/Arm_R/WeaponMount");
        }

        if (armRight != null || weaponMount != null)
        {
            Transform resolvedGun = PlayerVisualBuilder.EnsureGunModel(armRight, weaponMount);
            if (resolvedGun != null)
                gunModel = resolvedGun;
        }
        if (gunModel == null)
            gunModel = transform.Find("PlayerModel/AnimPivot/Arm_R/WeaponMount/GunModel");
        if (gunModel == null)
            gunModel = transform.Find("PlayerModel/AnimPivot/Arm_R/GunModel");

        CacheDefaults();
    }

    private void CacheDefaults()
    {
        if (animPivot == null && facingRoot != null)
            animPivot = facingRoot;

        if (animPivot != null)
        {
            defaultPivotScale = Vector3.one;
            defaultPivotPos = Vector3.zero;
            if (armLeft == null) armLeft = animPivot.Find("Arm_L");
            if (armRight == null) armRight = animPivot.Find("Arm_R");
        }

        if (facingRoot != null)
        {
            if (legLeft == null) legLeft = facingRoot.Find("Leg_L");
            if (legRight == null) legRight = facingRoot.Find("Leg_R");
        }

        if (legLeft != null) defaultLegLeftRot = legLeft.localRotation;
        if (legRight != null) defaultLegRightRot = legRight.localRotation;
        if (armLeft != null) defaultArmLeftRot = armLeft.localRotation;
        if (armRight != null) defaultArmRightRot = armRight.localRotation;

        if (weaponMount != null)
        {
            defaultWeaponRot = weaponMount.localRotation;
            defaultWeaponPos = weaponMount.localPosition;
        }

        if (gunModel != null)
        {
            defaultGunPos = gunModel.localPosition;
            defaultGunRot = gunModel.localRotation;
            gunModel.gameObject.SetActive(false);
        }
    }

    public void HandleRunAnimation(bool isMoving, Vector3 velocity, bool isSprinting = false, bool isDashing = false)
    {
        if (isDoingAction || animPivot == null) return;

        float speed = new Vector3(velocity.x, 0f, velocity.z).magnitude;
        float speedFactor = Mathf.Clamp01(speed / (isSprinting ? 13f : 8f));
        float targetTilt, targetWobble, targetBobY;
        float forwardLean = 0f;

        if (isDashing)
        {
            targetTilt = 28f;
            targetWobble = 0f;
            targetBobY = -0.04f;
            forwardLean = 18f;
            ApplyLegCycle(speedFactor, isSprinting, strideScale: 1.6f);
        }
        else if (isMoving)
        {
            float bobSpeed = runBobSpeed * (isSprinting ? 1.45f : 1f);
            float wave = Mathf.Sin(Time.time * bobSpeed * (0.8f + speedFactor * 0.4f));
            float bobWave = Mathf.Abs(wave);
            targetTilt = runTilt * (0.6f + speedFactor * 0.4f);
            targetWobble = wave * runWobble * (isSprinting ? 1.2f : 1f);
            targetBobY = bobWave * runBobAmount * (isSprinting ? 1.35f : 1f);
            forwardLean = isSprinting ? 14f * speedFactor : 6f * speedFactor;
            ApplyLegCycle(speedFactor, isSprinting);
        }
        else
        {
            float breathe = Mathf.Sin(Time.time * idleBreatheSpeed) * idleBreatheAmount;
            targetTilt = 0f;
            targetWobble = 0f;
            targetBobY = 0f;
            Vector3 targetScale = defaultPivotScale + new Vector3(breathe, -breathe, breathe) * 0.5f;
            animPivot.localScale = Vector3.Lerp(animPivot.localScale, targetScale, Time.deltaTime * 4f);
            ResetLimbRotations(Time.deltaTime * 6f);
        }

        currentTilt = Mathf.SmoothDamp(currentTilt, targetTilt + forwardLean, ref tiltVelocity, 0.08f);
        currentWobble = Mathf.SmoothDamp(currentWobble, targetWobble, ref wobbleVelocity, 0.08f);
        currentBob = Mathf.SmoothDamp(currentBob, targetBobY, ref bobVelocity, 0.08f);

        animPivot.localPosition = defaultPivotPos + new Vector3(0f, currentBob, 0f);
        animPivot.localRotation = Quaternion.Euler(currentTilt, 0f, currentWobble);
    }

    private void ApplyLegCycle(float speedFactor, bool isSprinting, float strideScale = 1f)
    {
        float bobSpeed = runBobSpeed * (isSprinting ? 1.45f : 1f);
        float phase = Time.time * bobSpeed * strideScale;
        float swing = Mathf.Sin(phase) * (isSprinting ? sprintLegSwing : walkLegSwing) * speedFactor;

        if (legLeft != null)
            legLeft.localRotation = defaultLegLeftRot * Quaternion.Euler(swing * 0.35f, 0f, 0f);
        if (legRight != null)
            legRight.localRotation = defaultLegRightRot * Quaternion.Euler(-swing * 0.35f, 0f, 0f);
        if (armLeft != null)
            armLeft.localRotation = defaultArmLeftRot * Quaternion.Euler(-swing * armSwingScale, 0f, 0f);
        if (armRight != null && weaponMount == null)
            armRight.localRotation = defaultArmRightRot * Quaternion.Euler(swing * armSwingScale * 0.5f, 0f, 0f);
    }

    public void TriggerAttack(WeaponData weapon, int comboIndex = 0)
    {
        ResolveRigReferences();

        if (weapon == null)
        {
            BeginAction(MeleeStickSwing(comboIndex));
            return;
        }

        if (weapon.firesProjectiles || weapon.attackStyle == WeaponAttackStyle.Ranged)
        {
            if (weapon.weaponId == "bow")
                BeginAction(BowDrawRoutine());
            else
                BeginAction(GunShootRoutine());
            return;
        }

        switch (weapon.weaponId)
        {
            case "scythe":
                BeginAction(ScytheSweepRoutine(comboIndex));
                break;
            case "sword":
                BeginAction(SwordThrustRoutine(comboIndex));
                break;
            case "volatile_edge":
                BeginAction(VolatileThrustRoutine(comboIndex));
                break;
            case "hammer":
                BeginAction(HammerStrikeRoutine(comboIndex));
                break;
            default:
                switch (weapon.attackStyle)
                {
                    case WeaponAttackStyle.Thrust:
                        BeginAction(SwordThrustRoutine(comboIndex));
                        break;
                    case WeaponAttackStyle.Crush:
                        BeginAction(HammerStrikeRoutine(comboIndex));
                        break;
                    case WeaponAttackStyle.Sweep:
                        BeginAction(ScytheSweepRoutine(comboIndex));
                        break;
                    default:
                        BeginAction(MeleeStickSwing(comboIndex));
                        break;
                }
                break;
        }
    }

    public void TriggerAttack(int comboIndex = 0) => BeginAction(MeleeStickSwing(comboIndex));

    public void TriggerRangedAttack() => BeginAction(BowDrawRoutine());

    public void TriggerHeavyAttack(WeaponData weapon)
    {
        ResolveRigReferences();

        if (weapon == null)
        {
            BeginAction(HeavyAttackRoutine(WeaponCastType.SpinAOE));
            return;
        }

        switch (weapon.weaponId)
        {
            case "volatile_edge":
                BeginAction(VolatileSurgeRoutine());
                break;
            case "scythe":
                BeginAction(ScytheHeavySpinRoutine());
                break;
            case "sword":
                BeginAction(SwordLungeHeavyRoutine());
                break;
            case "bow":
                BeginAction(BowVolleyHeavyRoutine());
                break;
            case "hammer":
                BeginAction(HammerSlamHeavyRoutine());
                break;
            default:
                BeginAction(HeavyAttackRoutine(weapon.castType));
                break;
        }
    }

    public void TriggerHeavyAttack(WeaponCastType heavyType) => BeginAction(HeavyAttackRoutine(heavyType));

    private void BeginAction(IEnumerator routine)
    {
        if (activeActionRoutine != null)
        {
            StopCoroutine(activeActionRoutine);
            activeActionRoutine = null;
            ResetPoseImmediate();
        }

        isDoingAction = false;
        activeActionRoutine = StartCoroutine(RunAction(routine));
    }

    public void ResetPoseImmediate()
    {
        isDoingAction = false;
        if (animPivot != null)
        {
            animPivot.localRotation = Quaternion.identity;
            animPivot.localScale = defaultPivotScale;
            animPivot.localPosition = defaultPivotPos;
        }

        if (weaponMount != null)
        {
            weaponMount.localRotation = defaultWeaponRot;
            weaponMount.localPosition = defaultWeaponPos;
        }

        if (legLeft != null) legLeft.localRotation = defaultLegLeftRot;
        if (legRight != null) legRight.localRotation = defaultLegRightRot;
        if (armLeft != null) armLeft.localRotation = defaultArmLeftRot;
        if (armRight != null) armRight.localRotation = defaultArmRightRot;
    }

    private IEnumerator RunAction(IEnumerator routine)
    {
        yield return routine;
        activeActionRoutine = null;
    }

    public void TriggerDash() => BeginAction(SmootherDash());
    public void TriggerCast()
    {
        ResolveRigReferences();
        BeginAction(GunShootRoutine());
    }
    public void TriggerHit() => BeginAction(SmootherHit());
    public void TriggerStun() => BeginAction(SmootherStun());
    public void TriggerDeath() => BeginAction(SmootherDeath());

    private void FinishAction()
    {
        EndAttackTrail();
        isDoingAction = false;
        activeActionRoutine = null;
    }

    IEnumerator ScytheSweepRoutine(int comboIndex)
    {
        isDoingAction = true;
        PrepareForAttack();
        BeginAttackTrail(new Vector3(0.5f, 0.85f, 0.1f));

        float side = comboIndex % 2 == 0 ? 1f : -1f;

        float timer = 0f;
        const float coilTime = 0.1f;
        while (timer < coilTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / coilTime);
            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(0f, side * 85f * t, side * 28f * t);
            if (weaponMount != null)
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(-10f, side * 95f * t, side * 15f * t);
            yield return null;
        }

        timer = 0f;
        const float swingTime = 0.45f;
        while (timer < swingTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / swingTime);
            float bodyYaw = Mathf.Lerp(side * 85f, -side * 100f, t);
            float bodyRoll = side * Mathf.Sin(t * Mathf.PI) * 35f;
            float bodyPitch = Mathf.Sin(t * Mathf.PI) * 20f;
            float weaponYaw = Mathf.Lerp(side * 95f, -side * 115f, t);
            float outreach = Mathf.Sin(t * Mathf.PI) * 0.6f;

            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(bodyPitch, bodyYaw, bodyRoll);
            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(8f, weaponYaw, side * 12f * (1f - t));
                weaponMount.localPosition = defaultWeaponPos + new Vector3(side * outreach * 0.3f, 0.06f, outreach * 0.15f);
            }
            yield return null;
        }

        EndAttackTrail();
        yield return ReturnToNormal(0.15f);
        FinishAction();
    }

    IEnumerator SwordThrustRoutine(int comboIndex)
    {
        isDoingAction = true;
        PrepareForAttack();
        BeginAttackTrail(new Vector3(0f, 0.5f, 1.2f));

        float timer = 0f;
        const float pullTime = 0.18f;
        while (timer < pullTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / pullTime);
            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 38f, t), 0f, 0f);
            if (armRight != null)
                armRight.localRotation = defaultArmRightRot * Quaternion.Euler(Mathf.Lerp(0f, -70f, t), 0f, 0f);
            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(0f, 55f, t), 0f, 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Lerp(0f, 0.12f, t), Mathf.Lerp(0f, -0.45f, t));
            }
            yield return null;
        }

        timer = 0f;
        const float lungeTime = 0.13f;
        while (timer < lungeTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / lungeTime);
            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(38f, -42f, t), 0f, 0f);
            if (armRight != null)
                armRight.localRotation = defaultArmRightRot * Quaternion.Euler(Mathf.Lerp(-70f, 88f, t), 0f, 0f);
            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(55f, -28f, t), 0f, 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Lerp(0.12f, -0.08f, t), Mathf.Lerp(-0.45f, 1.8f, t));
            }
            yield return null;
        }

        EndAttackTrail();
        yield return ReturnToNormal(0.15f);
        FinishAction();
    }

    IEnumerator VolatileThrustRoutine(int comboIndex)
    {
        isDoingAction = true;
        PrepareForAttack();
        BeginAttackTrail(new Vector3(0f, 0.7f, 0.35f));
        float duration = 0.14f + comboIndex * 0.01f;
        float side = comboIndex % 2 == 0 ? 1f : -1f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            float thrust = t < 0.35f ? Mathf.Lerp(0f, 1f, t / 0.35f) : Mathf.Lerp(1f, 0.1f, (t - 0.35f) / 0.65f);
            float jitter = Mathf.Sin(t * 48f) * 4f * thrust;

            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(8f, -22f, thrust), side * 8f * thrust, jitter);

            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(20f, -15f, thrust), side * 15f, jitter * 0.5f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(side * 0.04f * thrust, 0f, Mathf.Lerp(0f, 0.42f, thrust));
            }

            yield return null;
        }

        EndAttackTrail();
        yield return ReturnToNormal(0.08f);
        FinishAction();
    }

    IEnumerator HammerStrikeRoutine(int comboIndex)
    {
        isDoingAction = true;
        PrepareForAttack();
        BeginAttackTrail(new Vector3(0f, 1.05f, 0.06f));

        float timer = 0f;
        const float raiseTime = 0.22f;
        while (timer < raiseTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / raiseTime);
            if (animPivot != null)
            {
                animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -78f, t), 0f, 0f);
                animPivot.localScale = Vector3.Lerp(defaultPivotScale, new Vector3(0.82f, 1.22f, 0.82f), t);
                animPivot.localPosition = defaultPivotPos + new Vector3(0f, Mathf.Lerp(0f, 0.12f, t), 0f);
            }
            if (armLeft != null)
                armLeft.localRotation = defaultArmLeftRot * Quaternion.Euler(Mathf.Lerp(0f, -75f, t), 0f, 0f);
            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(0f, -125f, t), 0f, 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Lerp(0f, 0.4f, t), 0f);
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.03f);

        timer = 0f;
        const float slamTime = 0.14f;
        while (timer < slamTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / slamTime);
            float impactSquash = t < 0.7f ? Mathf.Lerp(1f, 0.5f, t / 0.7f) : Mathf.Lerp(0.5f, 0.85f, (t - 0.7f) / 0.3f);
            float impactWide = t < 0.7f ? Mathf.Lerp(0.82f, 1.45f, t / 0.7f) : Mathf.Lerp(1.45f, 1.05f, (t - 0.7f) / 0.3f);

            if (animPivot != null)
            {
                animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-78f, 32f, t), 0f, Mathf.Sin(t * 28f) * 8f * (1f - t));
                animPivot.localScale = new Vector3(impactWide, impactSquash, impactWide);
                animPivot.localPosition = defaultPivotPos + new Vector3(0f, Mathf.Lerp(0.12f, -0.18f, t), 0f);
            }
            if (armLeft != null)
                armLeft.localRotation = defaultArmLeftRot * Quaternion.Euler(Mathf.Lerp(-75f, 35f, t), 0f, 0f);
            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(-125f, 72f, t), 0f, 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Lerp(0.4f, -0.5f, t), Mathf.Lerp(0f, 0.22f, t));
            }
            yield return null;
        }

        ScreenShake.AddTrauma(0.22f);
        if (armLeft != null) armLeft.localRotation = defaultArmLeftRot;
        EndAttackTrail();
        yield return ReturnToNormal(0.2f);
        FinishAction();
    }

    IEnumerator MeleeStickSwing(int comboIndex)
    {
        isDoingAction = true;
        PrepareForAttack();
        BeginAttackTrail(new Vector3(0f, 0.65f, 0.25f));

        float duration = 0.24f + comboIndex * 0.04f;
        float sideTilt = (comboIndex % 2 == 0 ? 1f : -1f) * comboSideTilt;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            float bodyAngle = t < 0.35f
                ? Mathf.Lerp(0, meleeWindUp, t / 0.35f)
                : Mathf.Lerp(meleeWindUp, meleeSlam, (t - 0.35f) / 0.65f);

            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(bodyAngle, 0, sideTilt * (1f - t));

            if (weaponMount != null)
            {
                float weaponAngle = Mathf.Lerp(-20f, 95f, t);
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(weaponAngle, sideTilt * 0.5f, 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Sin(t * Mathf.PI) * 0.08f, 0f);
            }

            yield return null;
        }

        EndAttackTrail();
        yield return ReturnToNormal(0.14f);
        FinishAction();
    }

    IEnumerator BowDrawRoutine()
    {
        isDoingAction = true;
        PrepareForAttack();
        BeginAttackTrail(new Vector3(0f, 0.5f, 1.0f));

        float timer = 0f;
        const float turnTime = 0.2f;
        while (timer < turnTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / turnTime);
            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -10f, t), Mathf.Lerp(0f, 88f, t), Mathf.Lerp(0f, -15f, t));
            if (armLeft != null)
                armLeft.localRotation = defaultArmLeftRot * Quaternion.Euler(Mathf.Lerp(0f, -80f, t), 0f, 0f);
            if (armRight != null)
                armRight.localRotation = defaultArmRightRot * Quaternion.Euler(Mathf.Lerp(0f, -40f, t), Mathf.Lerp(0f, 25f, t), 0f);
            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(0f, -20f, t), Mathf.Lerp(0f, 32f, t), 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(Mathf.Lerp(0f, 0.32f, t), Mathf.Lerp(0f, 0.08f, t), Mathf.Lerp(0f, -0.1f, t));
            }
            yield return null;
        }

        timer = 0f;
        const float drawTime = 0.14f;
        while (timer < drawTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / drawTime);
            if (armRight != null)
                armRight.localRotation = defaultArmRightRot * Quaternion.Euler(-40f, Mathf.Lerp(25f, 72f, t), 0f);
            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(-10f + Mathf.Lerp(0f, -7f, t), 88f, -15f);
            yield return null;
        }

        if (armLeft != null)  armLeft.localRotation  = defaultArmLeftRot;
        if (armRight != null) armRight.localRotation = defaultArmRightRot;

        EndAttackTrail();
        yield return ReturnToNormal(0.15f);
        FinishAction();
    }

    IEnumerator ScytheHeavySpinRoutine()
    {
        isDoingAction = true;
        PrepareForAttack();
        const float duration = 0.68f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            float windUp = Mathf.Clamp01(t / 0.22f);
            float spin = t > 0.18f ? (t - 0.18f) / 0.82f : 0f;
            float spinEase = Mathf.SmoothStep(0f, 1f, spin);

            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(
                    Mathf.Lerp(0f, -35f, windUp) + Mathf.Sin(spinEase * 24f) * 12f,
                    spinEase * 1080f,
                    Mathf.Sin(spinEase * 32f) * 28f);

            if (armRight != null)
                armRight.localRotation = defaultArmRightRot * Quaternion.Euler(0f, spinEase * 720f, Mathf.Lerp(0f, 35f, windUp));

            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Sin(spinEase * 18f) * 40f, spinEase * 1260f, Mathf.Lerp(0f, 30f, windUp));
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, 0.08f, 0.22f + spinEase * 0.18f);
            }

            yield return null;
        }

        ScreenShake.AddTrauma(0.22f);
        yield return ReturnToNormal(0.24f);
        FinishAction();
    }

    IEnumerator SwordLungeHeavyRoutine()
    {
        isDoingAction = true;
        PrepareForAttack();
        const float duration = 0.55f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            float windUp = t < 0.32f ? t / 0.32f : 0f;
            float lunge = t >= 0.28f ? (t - 0.28f) / 0.72f : 0f;
            float lungeEase = Mathf.SmoothStep(0f, 1f, lunge);

            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(
                    Mathf.Lerp(10f, -35f, windUp) + Mathf.Lerp(0f, 55f, lungeEase),
                    0f, 0f);

            if (armRight != null)
                armRight.localRotation = defaultArmRightRot * Quaternion.Euler(Mathf.Lerp(0f, -50f, windUp) + Mathf.Lerp(0f, 80f, lungeEase), 0f, 0f);

            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(40f, -20f, lungeEase), 0f, 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Lerp(0.12f, -0.08f, lungeEase), Mathf.Lerp(-0.22f, 1.05f, lungeEase));
            }

            yield return null;
        }

        ScreenShake.AddTrauma(0.26f);
        yield return ReturnToNormal(0.2f);
        FinishAction();
    }

    IEnumerator BowVolleyHeavyRoutine()
    {
        isDoingAction = true;
        PrepareForAttack();

        for (int shot = 0; shot < 3; shot++)
        {
            float timer = 0f;
            const float drawDuration = 0.14f;
            while (timer < drawDuration)
            {
                timer += Time.deltaTime;
                float t = timer / drawDuration;
                float aimYaw = (shot - 1) * 12f;

                if (animPivot != null)
                    animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -16f, t), aimYaw, 0f);

                if (weaponMount != null)
                    weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(0f, -45f, t), aimYaw, 0f);

                yield return null;
            }

            yield return new WaitForSeconds(0.04f);
        }

        yield return ReturnToNormal(0.14f);
        FinishAction();
    }

    IEnumerator HammerSlamHeavyRoutine()
    {
        isDoingAction = true;
        PrepareForAttack();
        const float duration = 0.48f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            float raise = t < 0.35f ? t / 0.35f : 0f;
            float slam = t >= 0.32f ? (t - 0.32f) / 0.68f : 0f;

            if (animPivot != null)
            {
                float yLift = Mathf.Lerp(0f, 0.12f, raise) - Mathf.Lerp(0f, 0.18f, slam);
                animPivot.localPosition = defaultPivotPos + new Vector3(0f, yLift, 0f);
                animPivot.localRotation = Quaternion.Euler(
                    Mathf.Lerp(0f, -65f, raise) + Mathf.Lerp(0f, 40f, slam),
                    0f, Mathf.Sin(slam * 22f) * 10f);
            }

            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(0f, -90f, raise) + Mathf.Lerp(0f, 80f, slam), 0f, 0f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Lerp(0.25f, -0.4f, slam), 0f);
            }

            yield return null;
        }

        ScreenShake.AddTrauma(0.28f);
        yield return ReturnToNormal(0.2f);
        FinishAction();
    }

    IEnumerator HeavyAttackRoutine(WeaponCastType heavyType)
    {
        isDoingAction = true;
        PrepareForAttack();

        float duration = heavyType switch
        {
            WeaponCastType.ForwardDash => 0.32f,
            WeaponCastType.GroundSlam => 0.42f,
            WeaponCastType.ArcWave => 0.36f,
            _ => 0.38f
        };

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            switch (heavyType)
            {
                case WeaponCastType.ForwardDash:
                    if (animPivot != null)
                        animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-15f, 40f, t), 0f, 0f);
                    if (weaponMount != null)
                        weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(10f, 120f, t), 0f, 0f);
                    break;
                case WeaponCastType.GroundSlam:
                    if (animPivot != null)
                        animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -70f, t), 0f, Mathf.Sin(t * 20f) * 6f);
                    if (weaponMount != null)
                        weaponMount.localPosition = defaultWeaponPos + new Vector3(0f, Mathf.Lerp(0.2f, -0.35f, t), 0f);
                    break;
                case WeaponCastType.ArcWave:
                    if (animPivot != null)
                        animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-25f, 15f, t), Mathf.Lerp(-30f, 30f, t), 0f);
                    if (weaponMount != null)
                        weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(-10f, 80f, t), Mathf.Lerp(-40f, 40f, t), 0f);
                    break;
                default:
                    if (animPivot != null)
                        animPivot.localRotation = Quaternion.Euler(0f, t * 720f, Mathf.Sin(t * 24f) * 12f);
                    if (weaponMount != null)
                        weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(0f, t * 540f, 0f);
                    break;
            }

            yield return null;
        }

        yield return ReturnToNormal(0.18f);
        FinishAction();
    }

    IEnumerator VolatileSurgeRoutine()
    {
        isDoingAction = true;
        PrepareForAttack();
        const float duration = 0.4f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            float pulse = Mathf.Sin(t * 40f) * 8f;

            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-10f, 20f, t), t * 360f, pulse);

            if (weaponMount != null)
            {
                weaponMount.localRotation = defaultWeaponRot * Quaternion.Euler(Mathf.Lerp(15f, 95f, t), t * 540f, pulse * 0.5f);
                weaponMount.localPosition = defaultWeaponPos + new Vector3(Mathf.Sin(t * 24f) * 0.06f, 0f, 0f);
            }

            yield return null;
        }

        ScreenShake.AddTrauma(0.2f);
        yield return ReturnToNormal(0.16f);
        FinishAction();
    }

    IEnumerator GunShootRoutine()
    {
        isDoingAction = true;
        ResolveRigReferences();

        if (gunModel == null)
        {
            isDoingAction = false;
            yield break;
        }

        SetWeaponVisible(false);
        SetGunVisible(true);
        ResetLimbRotations(1f);

        float timer = 0f;
        const float duration = 0.28f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            if (animPivot != null)
            {
                float lean = t < 0.2f ? Mathf.Lerp(0f, -8f, t / 0.2f) : Mathf.Lerp(-8f, 2f, (t - 0.2f) / 0.8f);
                animPivot.localRotation = Quaternion.Euler(lean, 0f, 0f);
            }

            if (gunModel != null)
            {
                float kick = t < 0.15f ? 0f : Mathf.Sin((t - 0.15f) * 18f) * 0.06f * (1f - t);
                gunModel.localPosition = defaultGunPos + new Vector3(0f, kick, kick * 0.5f);
                gunModel.localRotation = defaultGunRot * Quaternion.Euler(kick * 40f, 0f, 0f);
            }

            yield return null;
        }

        SetGunVisible(false);
        SetWeaponVisible(true);
        yield return ReturnToNormal(0.12f);
        FinishAction();
    }

    IEnumerator SmootherDash()
    {
        isDoingAction = true;
        if (animPivot != null)
            animPivot.localScale = new Vector3(1.25f, 0.55f, 1.25f);

        float timer = 0f;
        while (timer < 0.2f)
        {
            timer += Time.deltaTime;
            if (animPivot != null)
            {
                animPivot.localRotation = Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(50, 0, 0), timer * 8f);
                animPivot.localScale = Vector3.Lerp(animPivot.localScale, new Vector3(0.65f, 0.65f, 1.5f), Time.deltaTime * 12f);
            }
            yield return null;
        }

        yield return ReturnToNormal(0.25f);
        FinishAction();
    }

    IEnumerator SmootherHit()
    {
        isDoingAction = true;
        float timer = 0f;
        while (timer < 0.2f)
        {
            timer += Time.deltaTime;
            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(timer * 40f) * 15f);
            yield return null;
        }
        yield return ReturnToNormal(0.15f);
        FinishAction();
    }

    IEnumerator SmootherStun()
    {
        isDoingAction = true;
        float timer = 0f;
        while (timer < 0.4f)
        {
            timer += Time.deltaTime;
            if (animPivot != null)
                animPivot.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(timer * 30f) * 20f);
            yield return null;
        }
        FinishAction();
    }

    IEnumerator SmootherDeath()
    {
        isDoingAction = true;

        if (legLeft != null) legLeft.localRotation = defaultLegLeftRot;
        if (legRight != null) legRight.localRotation = defaultLegRightRot;
        if (armLeft != null) armLeft.localRotation = defaultArmLeftRot;
        if (armRight != null) armRight.localRotation = defaultArmRightRot;

        if (animPivot != null)
        {
            animPivot.localRotation = Quaternion.identity;
            animPivot.localPosition = defaultPivotPos;
            animPivot.localScale = defaultPivotScale;
        }

        const float fallDuration = 0.75f;
        float timer = 0f;
        while (timer < fallDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / fallDuration);

            if (animPivot != null)
            {
                animPivot.localRotation = Quaternion.Euler(
                    Mathf.Lerp(0f, -86f, t),
                    0f,
                    Mathf.Lerp(0f, -10f, t));
                animPivot.localScale = Vector3.Lerp(defaultPivotScale, defaultPivotScale * 0.88f, t);
            }

            if (legLeft != null)
                legLeft.localRotation = Quaternion.Slerp(legLeft.localRotation, defaultLegLeftRot, Time.deltaTime * 8f);
            if (legRight != null)
                legRight.localRotation = Quaternion.Slerp(legRight.localRotation, defaultLegRightRot, Time.deltaTime * 8f);

            yield return null;
        }
    }

    // Clears death pose after respawn or hub return.
    public void ResetFromDeath()
    {
        StopAllCoroutines();
        activeActionRoutine = null;
        ResetPoseImmediate();
    }

    private void PrepareForAttack()
    {
        SetGunVisible(false);
        SetWeaponVisible(true);
        ResetLimbRotations(1f);
    }

    private void BeginAttackTrail(Vector3 tipLocalOffset)
    {
        if (weaponMount == null) return;
        if (weaponTrail == null)
            weaponTrail = WeaponAttackTrail.Ensure(weaponMount);
        weaponTrail.SetTipLocalOffset(tipLocalOffset);
        weaponTrail.Begin();
    }

    private void EndAttackTrail()
    {
        weaponTrail?.End();
    }

    private void ResetLimbRotations(float t)
    {
        if (legLeft != null)
            legLeft.localRotation = Quaternion.Slerp(legLeft.localRotation, defaultLegLeftRot, t);
        if (legRight != null)
            legRight.localRotation = Quaternion.Slerp(legRight.localRotation, defaultLegRightRot, t);
        if (armLeft != null)
            armLeft.localRotation = Quaternion.Slerp(armLeft.localRotation, defaultArmLeftRot, t);
        if (armRight != null)
            armRight.localRotation = Quaternion.Slerp(armRight.localRotation, defaultArmRightRot, t);
    }

    IEnumerator ReturnToNormal(float time)
    {
        if (animPivot == null && weaponMount == null)
            yield break;

        float timer = 0f;
        Quaternion startRot = animPivot != null ? animPivot.localRotation : Quaternion.identity;
        Vector3 startScale = animPivot != null ? animPivot.localScale : Vector3.one;
        Vector3 startPos = animPivot != null ? animPivot.localPosition : Vector3.zero;
        Quaternion startWeaponRot = weaponMount != null ? weaponMount.localRotation : Quaternion.identity;
        Vector3 startWeaponPos = weaponMount != null ? weaponMount.localPosition : Vector3.zero;
        Quaternion startLegL = legLeft != null ? legLeft.localRotation : Quaternion.identity;
        Quaternion startLegR = legRight != null ? legRight.localRotation : Quaternion.identity;
        Quaternion startArmL = armLeft != null ? armLeft.localRotation : Quaternion.identity;
        Quaternion startArmR = armRight != null ? armRight.localRotation : Quaternion.identity;

        while (timer < time)
        {
            timer += Time.deltaTime;
            float t = timer / time;
            if (animPivot != null)
            {
                animPivot.localRotation = Quaternion.Slerp(startRot, Quaternion.identity, t);
                animPivot.localScale = Vector3.Lerp(startScale, defaultPivotScale, t);
                animPivot.localPosition = Vector3.Lerp(startPos, defaultPivotPos, t);
            }

            if (weaponMount != null)
            {
                weaponMount.localRotation = Quaternion.Slerp(startWeaponRot, defaultWeaponRot, t);
                weaponMount.localPosition = Vector3.Lerp(startWeaponPos, defaultWeaponPos, t);
            }

            if (legLeft != null) legLeft.localRotation = Quaternion.Slerp(startLegL, defaultLegLeftRot, t);
            if (legRight != null) legRight.localRotation = Quaternion.Slerp(startLegR, defaultLegRightRot, t);
            if (armLeft != null) armLeft.localRotation = Quaternion.Slerp(startArmL, defaultArmLeftRot, t);
            if (armRight != null) armRight.localRotation = Quaternion.Slerp(startArmR, defaultArmRightRot, t);

            yield return null;
        }

        if (animPivot != null)
        {
            animPivot.localRotation = Quaternion.identity;
            animPivot.localScale = defaultPivotScale;
            animPivot.localPosition = defaultPivotPos;
        }

        if (weaponMount != null)
        {
            weaponMount.localRotation = defaultWeaponRot;
            weaponMount.localPosition = defaultWeaponPos;
        }

        ResetLimbRotations(1f);
    }

    private void SetGunVisible(bool visible)
    {
        if (gunModel == null) return;

        gunModel.gameObject.SetActive(visible);
        if (!visible) return;

        foreach (Renderer renderer in gunModel.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = true;
    }

    private void SetWeaponVisible(bool visible)
    {
        if (weaponMount == null) return;

        weaponMount.gameObject.SetActive(true);
        foreach (Renderer renderer in weaponMount.GetComponentsInChildren<Renderer>(true))
        {
            if (gunModel != null && renderer.transform.IsChildOf(gunModel))
                continue;

            renderer.enabled = visible;
        }
    }
}

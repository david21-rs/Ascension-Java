using UnityEngine;

public static class PlayerVisualBuilder
{
    private static readonly Vector3 ModelRootOffset = new Vector3(0f, -1f, 0f);
    private static readonly Vector3 LegLocalPosition = new Vector3(0f, 0.28f, 0f);
    private static readonly Vector3 LegLocalScale = new Vector3(0.16f, 0.28f, 0.16f);

    public static Transform Build(GameObject player)
    {
        Transform existingModel = player.transform.Find("PlayerModel");
        if (existingModel != null)
        {
            FixRigHierarchy(existingModel);
            return WireReferences(player, existingModel);
        }

        Transform legacyModel = player.transform.Find("Model");
        if (legacyModel != null)
        {
            foreach (Renderer r in legacyModel.GetComponentsInChildren<Renderer>())
                r.enabled = false;
        }

        Renderer capsuleRenderer = player.GetComponent<Renderer>();
        if (capsuleRenderer != null)
            capsuleRenderer.enabled = false;

        GameObject modelRoot = new GameObject("PlayerModel");
        modelRoot.transform.SetParent(player.transform, false);
        modelRoot.transform.localPosition = ModelRootOffset;

        GameObject animPivot = new GameObject("AnimPivot");
        animPivot.transform.SetParent(modelRoot.transform, false);

        Material skin = MaterialFactory.CreateCharacterMaterial(new Color(0.92f, 0.78f, 0.68f));
        Material coat = MaterialFactory.CreateCharacterMaterial(new Color(0.15f, 0.22f, 0.38f));
        Material accent = MaterialFactory.CreateCharacterMaterial(new Color(0.55f, 0.85f, 1f));
        Material boot = MaterialFactory.CreateCharacterMaterial(new Color(0.12f, 0.12f, 0.14f));

        CreatePart(animPivot.transform, "Torso", PrimitiveType.Cube, new Vector3(0f, 0.85f, 0f),
            new Vector3(0.55f, 0.7f, 0.32f), coat);
        CreatePart(animPivot.transform, "ChestAccent", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.12f),
            new Vector3(0.25f, 0.35f, 0.06f), accent);
        CreatePart(animPivot.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.45f, 0f),
            new Vector3(0.38f, 0.4f, 0.38f), skin);
        CreatePart(animPivot.transform, "Hair", PrimitiveType.Cube, new Vector3(0f, 1.62f, -0.02f),
            new Vector3(0.42f, 0.14f, 0.4f), MaterialFactory.CreateCharacterMaterial(new Color(0.18f, 0.14f, 0.1f)));
        CreatePart(animPivot.transform, "Cape", PrimitiveType.Cube, new Vector3(0f, 0.9f, -0.18f),
            new Vector3(0.62f, 0.75f, 0.08f), MaterialFactory.CreateCharacterMaterial(new Color(0.08f, 0.1f, 0.18f)));

        CreatePart(modelRoot.transform, "Leg_L", PrimitiveType.Cylinder,
            new Vector3(-0.14f, LegLocalPosition.y, 0f), LegLocalScale, boot);
        CreatePart(modelRoot.transform, "Leg_R", PrimitiveType.Cylinder,
            new Vector3(0.14f, LegLocalPosition.y, 0f), LegLocalScale, boot);

        CreatePart(animPivot.transform, "Arm_L", PrimitiveType.Cylinder, new Vector3(-0.38f, 0.95f, 0f),
            new Vector3(0.12f, 0.32f, 0.12f), coat);
        CreatePart(animPivot.transform, "Arm_R", PrimitiveType.Cylinder, new Vector3(0.38f, 0.95f, 0f),
            new Vector3(0.12f, 0.32f, 0.12f), coat);

        return WireReferences(player, modelRoot.transform);
    }

    public static void FixRigHierarchy(Transform modelRoot)
    {
        if (modelRoot == null) return;

        modelRoot.localPosition = ModelRootOffset;
        modelRoot.localRotation = Quaternion.identity;

        Transform animPivot = modelRoot.Find("AnimPivot");
        if (animPivot == null) return;

        ReparentLeg(modelRoot, animPivot, "Leg_L", new Vector3(-0.14f, LegLocalPosition.y, 0f));
        ReparentLeg(modelRoot, animPivot, "Leg_R", new Vector3(0.14f, LegLocalPosition.y, 0f));

        animPivot.localRotation = Quaternion.identity;
        animPivot.localPosition = Vector3.zero;
        animPivot.localScale = Vector3.one;
    }

    private static void ReparentLeg(Transform modelRoot, Transform animPivot, string legName, Vector3 localPos)
    {
        Transform leg = animPivot.Find(legName) ?? modelRoot.Find(legName);
        if (leg == null) return;

        leg.SetParent(modelRoot, false);
        leg.localPosition = localPos;
        leg.localRotation = Quaternion.identity;
        leg.localScale = LegLocalScale;
    }

    /// <summary>Ensures the sidearm pistol exists on the weapon mount (E / Cast).</summary>
    public static Transform EnsureGunModel(Transform armRight, Transform weaponMount = null)
    {
        Transform mount = weaponMount != null ? weaponMount : armRight != null ? armRight.Find("WeaponMount") : null;
        Transform parent = mount != null ? mount : armRight;
        if (parent == null) return null;

        Transform existing = parent.Find("GunModel");
        if (existing == null && armRight != null && parent != armRight)
            existing = armRight.Find("GunModel");

        if (existing != null)
        {
            ApplyGunMountTransform(existing, parent);
            return existing;
        }

        return CreateGunModel(parent);
    }

    private static void ApplyGunMountTransform(Transform gun, Transform parent)
    {
        if (gun.parent != parent)
            gun.SetParent(parent, false);

        gun.localScale = Vector3.one * WeaponController.GetSidearmVisualScale();
        gun.localPosition = Vector3.zero;
        gun.localRotation = Quaternion.identity;
        AlignGunToGrip(gun);
    }

    private static Transform CreateGunModel(Transform parent)
    {
        GameObject gunRoot = new GameObject("GunModel");
        gunRoot.transform.SetParent(parent, false);
        gunRoot.transform.localPosition = Vector3.zero;
        gunRoot.transform.localRotation = Quaternion.identity;
        gunRoot.transform.localScale = Vector3.one * WeaponController.GetSidearmVisualScale();
        gunRoot.SetActive(false);

        GameObject gripPivot = new GameObject("Grip");
        gripPivot.transform.SetParent(gunRoot.transform, false);
        gripPivot.transform.localPosition = new Vector3(0f, -0.02f, -0.06f);

        Material gunMat = MaterialFactory.CreateCharacterMaterial(new Color(0.2f, 0.22f, 0.28f));
        Material barrelMat = MaterialFactory.CreateCharacterMaterial(new Color(0.35f, 0.38f, 0.45f));

        CreatePart(gunRoot.transform, "GripMesh", PrimitiveType.Cube, new Vector3(0f, -0.04f, -0.02f),
            new Vector3(0.08f, 0.14f, 0.1f), gunMat);
        CreatePart(gunRoot.transform, "Body", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.08f),
            new Vector3(0.1f, 0.1f, 0.28f), gunMat);
        CreatePart(gunRoot.transform, "Barrel", PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0.26f),
            new Vector3(0.05f, 0.16f, 0.05f), barrelMat);
        CreatePart(gunRoot.transform, "Slide", PrimitiveType.Cube, new Vector3(0f, 0.05f, 0.12f),
            new Vector3(0.09f, 0.05f, 0.18f), barrelMat);

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(gunRoot.transform, false);
        muzzle.transform.localPosition = new Vector3(0f, 0.03f, 0.42f);

        AlignGunToGrip(gunRoot.transform);
        return gunRoot.transform;
    }

    private static void AlignGunToGrip(Transform gunRoot)
    {
        Transform grip = gunRoot.Find("Grip");
        if (grip == null) return;

        gunRoot.localPosition = -grip.localPosition;
        gunRoot.localRotation = Quaternion.Inverse(grip.localRotation);
    }

    private static Transform WireReferences(GameObject player, Transform modelRoot)
    {
        FixRigHierarchy(modelRoot);

        Transform animPivot = modelRoot.Find("AnimPivot");
        Transform armRight = animPivot != null ? animPivot.Find("Arm_R") : null;

        Transform mount = ResolveWeaponMount(player.transform, armRight);
        Transform gun = EnsureGunModel(armRight, mount);

        PlayerProceduralAnim anim = player.GetComponent<PlayerProceduralAnim>();
        if (anim != null)
        {
            anim.SetModelTransform(modelRoot);
            anim.SetActionReferences(mount, gun);
        }

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null)
            movement.SetModelTransform(modelRoot);

        WeaponController weaponController = player.GetComponent<WeaponController>();
        weaponController?.BindWeaponMount(mount);

        return modelRoot;
    }

    private static Transform ResolveWeaponMount(Transform player, Transform armRight)
    {
        Transform mount = FindExistingWeaponMount(player);
        if (mount == null)
        {
            GameObject mountObj = new GameObject("WeaponMount");
            mount = mountObj.transform;
        }

        if (armRight != null)
        {
            mount.SetParent(armRight, false);
            mount.localPosition = new Vector3(0.08f, -0.38f, 0.72f);
            mount.localRotation = Quaternion.Euler(62f, -24f, 0f);
        }
        else
        {
            mount.SetParent(player, false);
            mount.localPosition = new Vector3(0.42f, 1.05f, 0.18f);
            mount.localRotation = Quaternion.identity;
        }

        mount.gameObject.SetActive(true);
        CleanupDuplicateMounts(player, mount);
        return mount;
    }

    private static Transform FindExistingWeaponMount(Transform player)
    {
        Transform onArm = player.Find("PlayerModel/AnimPivot/Arm_R/WeaponMount");
        if (onArm != null) return onArm;

        Transform direct = player.Find("WeaponMount");
        if (direct != null) return direct;

        Transform best = null;
        int bestChildCount = -1;
        foreach (Transform child in player.GetComponentsInChildren<Transform>(true))
        {
            if (child.name != "WeaponMount") continue;
            int count = child.childCount;
            if (count > bestChildCount)
            {
                best = child;
                bestChildCount = count;
            }
        }

        return best;
    }

    private static void CleanupDuplicateMounts(Transform player, Transform keep)
    {
        foreach (Transform child in player.GetComponentsInChildren<Transform>(true))
        {
            if (child.name != "WeaponMount" || child == keep) continue;
            if (child.childCount == 0)
                Object.Destroy(child.gameObject);
        }
    }

    private static void CreatePart(Transform parent, string name, PrimitiveType type, Vector3 localPos,
        Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.identity;
        Object.Destroy(part.GetComponent<Collider>());
        part.GetComponent<Renderer>().sharedMaterial = material;
    }
}

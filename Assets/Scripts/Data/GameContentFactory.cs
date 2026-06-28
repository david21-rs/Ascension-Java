using UnityEngine;

public static class GameContentFactory
{
    public static GameDatabase CreateDefaultDatabase()
    {
        GameDatabase db = ScriptableObject.CreateInstance<GameDatabase>();

        BooleanCoinEffect booleanEffect = ScriptableObject.CreateInstance<BooleanCoinEffect>();
        FieldNotesEffect fieldNotesEffect = ScriptableObject.CreateInstance<FieldNotesEffect>();
        ForLoopCharmEffect forLoopEffect = ScriptableObject.CreateInstance<ForLoopCharmEffect>();
        TryCatchSigilEffect tryCatchEffect = ScriptableObject.CreateInstance<TryCatchSigilEffect>();
        ImmutablePlateEffect immutableEffect = ScriptableObject.CreateInstance<ImmutablePlateEffect>();
        InterfaceWandEffect interfaceEffect = ScriptableObject.CreateInstance<InterfaceWandEffect>();

        db.items = new[]
        {
            CreateItem("Boolean Coin", ItemRarity.Common,
                "A coin that flips between two modes every few seconds.",
                "Alternates bonus damage and extended reach.",
                "Booleans hold true or false until you change them explicitly.",
                "Java Language Specification", booleanEffect, 20),
            CreateItem("Gosling's Field Notes", ItemRarity.Uncommon,
                "Margin notes from the language's creator.",
                "Regenerates health while out of combat. Stacks shorten the interval.",
                "Variables keep their value until reassigned.",
                "Arnold, Gosling & Holmes (2005)", fieldNotesEffect, 30),
            CreateItem("For Loop Charm", ItemRarity.Rare,
                "A charm etched with for(int i=0; i<n; i++).",
                "On hit, bounces to up to 3 nearby enemies at decaying damage.",
                "For loops iterate a fixed, predictable number of times.",
                "Java Language Specification", forLoopEffect, 40),
            CreateItem("Try-Catch Sigil", ItemRarity.Legendary,
                "A protective sigil that catches fatal errors once per room.",
                "Survive one lethal hit per room at 1 HP.",
                "Try/catch lets you handle exceptions instead of crashing.",
                "Bloch, Effective Java (2018)", tryCatchEffect, 50),
            CreateItem("Immutable Plate", ItemRarity.Uncommon,
                "Armor that refuses to change state.",
                "Reduces incoming damage by 12%.",
                "final fields and immutable objects cannot be reassigned after construction.",
                "Bloch, Effective Java", immutableEffect, 35),
            CreateItem("Interface Wand", ItemRarity.Rare,
                "A wand that only works when you are desperate.",
                "Deal 35% more damage while below 35% health.",
                "An interface defines a contract. Implementations can behave differently under pressure.",
                "Gosling et al., JLS", interfaceEffect, 45)
        };

        db.dialogueSequences = new[]
        {
            CreateDialogue("opening", "Opening Scene", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Oh good. You initialised. Wasn't sure if you would."),
                ("James Gosling", "You're a new object. Blank constructor. No fields set yet. That explains the confusion."),
                ("James Gosling", "The enemies here are broken code given bodies. You don't beat them by mashing buttons. You beat them by understanding the mistake."),
                ("James Gosling", "That drifting shape is a NullPointer, a reference pointing at nothing. Touch it and your controls lock, same as a crash mid-instruction."),
                ("James Gosling", "Clear the rooms. Pick up memory fragments. Read what you unlock. Knowledge is the only weapon that works in this runtime.")
            }),
            CreateDialogue("first_room_cleared", "After First Room", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "You picked that up. Good. Those are memory fragments from before the crash."),
                ("James Gosling", "Tony Hoare called the null reference his billion-dollar mistake. Java inherited it too."),
                ("James Gosling", "Before you use anything, check that it exists. Liskov will quiz you at the next gate. Pay attention.")
            }),
            CreateDialogue("kill_nullpointer", "First NullPointer Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "NullPointer down. A reference pointing at nothing. Touch it and the program stops mid-thought."),
                ("James Gosling", "Hit them from range. Always check your references before you use them.")
            }),
            CreateDialogue("kill_stackoverflow", "First StackOverflow Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Stack cleared. A tower of method calls that never stopped growing."),
                ("James Gosling", "Recursion needs a base case. Peel frames from range. Don't let it collapse on you in melee.")
            }),
            CreateDialogue("kill_outofmemory", "First OutOfMemory Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Memory leak contained. Objects nobody references should be collected."),
                ("James Gosling", "Keep a reference and the garbage collector can't help you. Kill it fast. Time is the threat.")
            }),
            CreateDialogue("kill_concurrentmod", "First ConcurrentModification Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "ConcurrentModification handled. Don't change a collection while you're iterating it."),
                ("James Gosling", "Every clone was the same list pretending to be different. Find the real one and keep swinging.")
            }),
            // ── Act 2 kill dialogues ───────────────────────────────────────────────
            CreateDialogue("kill_classcast", "First ClassCast Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "ClassCastException silenced. A type forced into a role it was never designed for."),
                ("James Gosling", "Check with instanceof before you cast. Never assume. The runtime knows what it actually holds.")
            }),
            CreateDialogue("kill_arrayindex", "First ArrayIndex Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "ArrayIndexOutOfBounds contained. Arrays start at zero, not one."),
                ("James Gosling", "Length minus one is your last valid slot. Exceed it and the runtime stops you cold.")
            }),
            CreateDialogue("kill_illegalstate", "First IllegalState Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "IllegalStateException resolved. The object was not ready for that call."),
                ("James Gosling", "Order of operations matters. Build your objects properly before you act on them.")
            }),
            CreateDialogue("kill_deadlock", "First Deadlock Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Deadlock broken. Two threads waiting forever for each other's lock."),
                ("James Gosling", "Consistent lock ordering stops the circle. Never let two threads wait on each other indefinitely.")
            }),
            // ── Act 3 kill dialogues ───────────────────────────────────────────────
            CreateDialogue("kill_racecondition", "First RaceCondition Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Race condition neutralised. Timing decided the outcome, not logic."),
                ("James Gosling", "Shared mutable state without synchronisation is a gamble. volatile and synchronized exist for a reason.")
            }),
            CreateDialogue("kill_bufferoverflow", "First BufferOverflow Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Buffer overflow sealed. Writing past the boundary corrupts everything adjacent."),
                ("James Gosling", "Java's bounds checks protect you here. In native code you check your own buffers. Don't skip it.")
            }),
            CreateDialogue("kill_unsupportedoperation", "First UnsupportedOperation Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "UnsupportedOperationException refused. That collection does not permit structural modification."),
                ("James Gosling", "Read the contract before you call. Unmodifiable views will throw on add or remove every time.")
            }),
            CreateDialogue("kill_securityexception", "First SecurityException Kill", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "SecurityException blocked. The policy said no, and the policy was right."),
                ("James Gosling", "Least privilege is not optional. Ask for only what you need, and guard what you have.")
            }),
            CreateDialogue("shop_bloch", "Bloch Shop", new Color(1f, 0.75f, 0.4f), new[]
            {
                ("Joshua Bloch", "You made it to the shop. Name's Bloch. I wrote Effective Java. Literally."),
                ("Joshua Bloch", "Exception handling is not optional. Plan for failure or failure finds you."),
                ("Joshua Bloch", "Give every magic number a name. Pick something solid. Immutability is a good instinct.")
            }),
            CreateDialogue("death", "Death Screen", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Process finished with exit code 1."),
                ("James Gosling", "Back to the hub. Rest, swap weapons, practice what you've learned, then try again."),
                ("James Gosling", "Every death has a reason. Find it. Fix the language. Save the runtime.")
            }),
            CreateDialogue("hub_welcome", "Hub Welcome", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Welcome to the Syntax Realm hub. Safe zone. No Errors spawn here."),
                ("James Gosling", "Talk to us, swap weapons with Tab, practice quizzes with Barbara. When you're ready, enter the gate.")
            }),
            CreateDialogue("hub_death_return", "Return After Death", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "You're back. The hub's safe. Take a breath."),
                ("James Gosling", "Review your codex, practice a quiz, pick your weapon. The Realm will still be there when you walk through the gate.")
            }),
            CreateDialogue("hub_gosling", "Hub Between Runs", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Back again. Good. The Realm's the same. You're not."),
                ("James Gosling", "Use what you learned. The Errors don't change. Your responses can.")
            }),
            CreateDialogue("hub_gosling_values", "Values and References", new Color(0.6f, 0.85f, 1f), new[]
            {
                ("James Gosling", "Come here. Two kinds of things in Java, and the difference is the whole game."),
                ("James Gosling", "Primitives (int, boolean, double): the variable holds the value directly. Copy it and you get a separate copy."),
                ("James Gosling", "Everything else is a reference. The object lives in memory; your variable holds the address, not the object."),
                ("James Gosling", "Copy a reference and you copy the pointer. Two names, one array. Change it through either and both see it. This bites everyone eventually.")
            }),
            CreateDialogue("hub_bloch_magic", "Magic Numbers", new Color(1f, 0.75f, 0.4f), new[]
            {
                ("Joshua Bloch", "Free lesson. Bare numbers in code with no name are magic numbers. Nobody can tell what they mean."),
                ("Joshua Bloch", "Give it a name. static final int LOW_HEALTH_THRESHOLD = 30. Now the code reads like a sentence."),
                ("Joshua Bloch", "Change the threshold in one place instead of hunting through the file. Discipline, not cleverness.")
            })
        };

        db.codexEntries = new[]
        {
            // ── Act 1 ──────────────────────────────────────────────────────────────
            CreateCodex("nullpointer", "NullPointerException",
                "A reference pointing at nothing. Touching a NullPointer in combat stuns you, like a crash mid-instruction.",
                "String name;\nSystem.out.println(name.length()); // NullPointerException",
                "Java Language Specification; Hoare (2009), The Billion Dollar Mistake",
                "NullPointerException is thrown when an application attempts to use null in a case where an object is required. " +
                "These include: calling an instance method on a null reference, accessing or modifying a field on a null reference, " +
                "taking the length of null as if it were an array, or passing null as the array argument in a foreach loop. " +
                "In Java, reference variables do not point to objects until you assign one with new or a factory method. " +
                "Defensive programming means checking references before use, using Optional for nullable returns, and validating constructor inputs."),
            CreateCodex("stackoverflow", "StackOverflowError",
                "Infinite recursion fills the call stack until it runs out of frames.",
                "void countDown(int n) {\n  countDown(n - 1); // no base case\n}",
                "Java Language Specification; Cormen et al., Introduction to Algorithms",
                "Each method call pushes a stack frame containing local variables and return address. Recursion without a base case " +
                "creates unbounded frames until the JVM throws StackOverflowError. Iteration or tail-call-aware design avoids this. " +
                "In combat, the StackOverflow enemy grows taller with each recursive step until it collapses in a massive AOE."),
            CreateCodex("outofmemory", "OutOfMemoryError",
                "Memory leaks happen when obsolete objects stay reachable and the heap cannot grow further.",
                "List<String> leaking = new ArrayList<>();\nvoid add(String d) { leaking.add(d); }",
                "Bloch, Effective Java; Gosling et al., JLS",
                "The garbage collector frees objects that are unreachable from GC roots. If a collection, static field, or listener " +
                "still references data you no longer need, that memory stays allocated. Weak references, explicit clearing, and " +
                "avoiding accidental retention in caches prevent leaks. The OutOfMemory enemy grows over time until it slams the arena."),
            CreateCodex("concurrentmod", "ConcurrentModificationException",
                "Never change a collection while iterating it unless you use the iterator's remove method.",
                "for (Item i : list) { list.remove(i); } // unsafe",
                "Java Collections Framework; Bloch, Effective Java",
                "Enhanced for-loops use iterators internally. Structural modification during iteration invalidates the iterator and " +
                "throws ConcurrentModificationException. Safe patterns: iterator.remove(), removeIf, collecting to a new list, " +
                "or CopyOnWriteArrayList when reads dominate. The ConcurrentModification enemy spawns clones to simulate shared mutable state."),

            // ── Act 2 ──────────────────────────────────────────────────────────────
            CreateCodex("classcast", "ClassCastException",
                "Forcing an object into an incompatible type at runtime. ClassCast mimics your weapon style and corrupts unpredictably.",
                "Object x = \"hello\";\nInteger n = (Integer) x; // ClassCastException",
                "Bloch, Effective Java (2018), Item 61",
                "A cast tells the compiler to treat a reference as another type. If the actual runtime object is not an instance of " +
                "that type, the JVM throws ClassCastException. Always use instanceof before a downcast. The ClassCast enemy copies " +
                "your last attack style and becomes frenzied below 30% HP."),
            CreateCodex("arrayindex", "ArrayIndexOutOfBoundsException",
                "Accessing an array with an index outside the range 0 to length-1.",
                "int[] a = {10, 20, 30};\nSystem.out.println(a[3]); // ArrayIndexOutOfBoundsException",
                "Gosling et al., Java Language Specification (2024), Arrays",
                "Array indices are strictly bounded: 0 is the first, length-1 is the last. Access below 0 or at length or above " +
                "causes ArrayIndexOutOfBoundsException at runtime. The ArrayIndex enemy charges on invalid access and stuns itself " +
                "on walls — predict its pattern and bait it."),
            CreateCodex("illegalstate", "IllegalStateException",
                "Calling a method when the object is not in the correct state to handle it.",
                "Scanner sc = new Scanner(System.in);\nsc.close();\nsc.nextLine(); // IllegalStateException",
                "Bloch, Effective Java (2018), Item 69",
                "IllegalStateException signals that a method was called at the wrong time relative to object state. Iterators " +
                "throw it if remove() is called without a preceding next(), for example. The IllegalState enemy cycles valid (green) " +
                "and invalid (red, faster, takes 2x damage) states and can heal during yellow transitions if uninterrupted."),
            CreateCodex("deadlock", "Deadlock",
                "Two threads blocked forever waiting for each other's locked resource.",
                "// Thread A: synchronized(lockA) { synchronized(lockB) { ... } }\n// Thread B: synchronized(lockB) { synchronized(lockA) { ... } }\n// -> Deadlock",
                "Goetz et al., Java Concurrency in Practice (2006), Chapter 10",
                "Deadlock requires four conditions: mutual exclusion, hold-and-wait, no preemption, circular waiting. " +
                "Consistent lock ordering across threads breaks the circle. Timed tryLock and lock hierarchies prevent it in production. " +
                "The Deadlock enemy spawns as a pair — kill one and finish the other before it respawns."),

            // ── Act 3 ──────────────────────────────────────────────────────────────
            CreateCodex("racecondition", "Race Condition",
                "Outcome depends on unpredictable thread timing. Speed and hitboxes desync — adapt, don't react.",
                "int counter = 0;\n// Thread A and B both do: counter++\n// Without sync: lost updates",
                "Goetz et al., Java Concurrency in Practice (2006), Chapter 2",
                "A race condition arises when correctness depends on the relative timing of multiple threads accessing shared " +
                "mutable state. Check-then-act sequences like if(x==null) x=new X() are not atomic and fail under concurrency. " +
                "synchronized, volatile, AtomicInteger, and immutability are the defences. The RaceCondition enemy's speed " +
                "changes randomly and its attack hitbox is desynced from its animation by half a second."),
            CreateCodex("bufferoverflow", "Buffer Overflow",
                "Writing past the end of an allocated buffer corrupts adjacent memory.",
                "int[] buf = new int[4];\nbuf[4] = 99; // ArrayIndexOutOfBoundsException in Java\n// In native code: silent memory corruption",
                "Oracle, JNI Specification (2024)",
                "Java's array bounds checking prevents the worst outcomes, but JNI native code must bound-check manually. " +
                "Buffer overflow is one of the most exploited classes of vulnerability in software history. " +
                "The BufferOverflow enemy leaves damaging corruption tiles; at 50% HP trails widen and freeze; at 20% fills the room."),
            CreateCodex("unsupportedoperation", "UnsupportedOperationException",
                "An operation not permitted by this implementation — commonly thrown by unmodifiable collections.",
                "List<String> ro = Collections.unmodifiableList(list);\nro.add(\"x\"); // UnsupportedOperationException",
                "Oracle, Java Collections Framework Documentation (2024)",
                "The Collections Framework contracts allow implementors to throw UnsupportedOperationException for optional " +
                "operations. List.of(), Map.of(), and Collections.unmodifiableX() all produce read-only views. " +
                "The UnsupportedOperation enemy rotates its supported attack every 5 seconds and counters unsupported player actions."),
            CreateCodex("securityexception", "SecurityException",
                "A security policy blocked an attempted operation. Kill auth tokens to earn temporary access.",
                "// Attempting a forbidden action:\nSystem.setProperty(\"...\", \"...\");\n// -> SecurityException",
                "Gosling et al., Java Language Specification (2024), Exceptions",
                "SecurityException is thrown by the security manager when code attempts a privileged operation that the policy " +
                "denies. Common triggers: reading system properties, creating class loaders, opening sockets, and reflection on " +
                "private members. The SecurityException enemy has a frontal shield that blocks damage; kill its auth tokens for " +
                "a 5-second window of vulnerability."),

            // ── Bosses ─────────────────────────────────────────────────────────────
            CreateCodex("boss_garbagecollector", "The Garbage Collector",
                "A massive runtime entity that aggressively reclaims memory — and anything else it can reach.",
                "System.gc(); // Suggests GC, but timing is not guaranteed",
                "Bloch, Effective Java (2018); Oracle GC Tuning Guide",
                "Java's garbage collector automatically frees memory that is no longer reachable. GC pauses can affect performance; " +
                "the GC boss simulates Stop-The-World pauses and memory pressure attacks. Understanding GC behavior helps you write " +
                "allocation-efficient code."),
            CreateCodex("boss_jvm", "The JVM",
                "The Java Virtual Machine itself — interpreter, JIT compiler, and runtime fused into one relentless opponent.",
                "// JVM interprets bytecode, JIT-compiles hot paths:\n// Interpreted → JIT → Fully Optimized",
                "Gosling et al., JLS; Oracle JVM Specification",
                "The JVM translates Java bytecode to native instructions at runtime. It starts interpreting and promotes frequently " +
                "executed code to JIT-compiled machine code. The JVM boss phases through Interpreted, JIT, and Fully Optimized " +
                "modes, adapting its strategy to your playstyle."),
            CreateCodex("boss_java", "Java",
                "Java itself — the language made manifest, cycling through every version in a final desperate recursion.",
                "// Java 8 → 17 → 21 → Evolved:\n// Each phase introduces new language features as weapons",
                "Gosling et al., JLS; OpenJDK Release Notes",
                "Java has evolved through many versions, each adding new language features. The Java boss cycles through Java 8 " +
                "(lambdas), Java 17 (sealed classes, records), Java 21 (virtual threads), and a final evolved form combining all " +
                "attacks simultaneously."),
        };

        db.quizzes = CreateDefaultQuizzes();
        AppendCodexFromData(db);

        return db;
    }

    private static void AppendCodexFromData(GameDatabase db)
    {
        // Enemy codex entries for Acts 2/3 and bosses are now hardcoded above.
        // This method is kept as a no-op so any remaining JSON-backed entries can
        // still be appended in the future without structural changes.
    }

    public static CodexEntry CreateCodexFromData(JournalEntryData data)
    {
        string body = $"{data.concept}\n\n{data.behavior}\n\nWeakness: {data.weakness}\n\n{data.educationalNote}";
        if (!string.IsNullOrEmpty(data.lore))
            body += $"\n\n{data.lore}";
        return CreateCodex(data.id, data.name, body, "", data.source, data.educationalNote);
    }

    public static WeaponData CreateScytheWeapon()
    {
        WeaponData scythe = ScriptableObject.CreateInstance<WeaponData>();
        scythe.weaponName = "Scythe";
        scythe.weaponId = "scythe";
        scythe.description = "Fast sweeps. Hits many foes and builds combos.";
        scythe.attackStyle = WeaponAttackStyle.Sweep;
        scythe.damage = 8f;
        scythe.attackSpeed = 2.5f;
        scythe.attackRange = 2.8f;
        scythe.attackAngle = 130f;
        scythe.knockbackForce = 3f;
        scythe.maxTargets = 8;
        scythe.canCombo = true;
        scythe.comboWindow = 0.6f;
        scythe.comboLength = 3;
        scythe.damageColor = new Color(1f, 0.65f, 0.1f);
        scythe.castName = "Reaper's Spiral";
        scythe.castDescription = "Spinning 360 slash. Hits everything nearby.";
        scythe.castType = WeaponCastType.SpinAOE;
        scythe.castDamage = 42f;
        scythe.castCooldown = 9f;
        scythe.castRange = 3.5f;
        scythe.castColor = new Color(1f, 0.55f, 0.15f);
        return scythe;
    }

    public static WeaponData CreateSwordWeapon()
    {
        WeaponData sword = ScriptableObject.CreateInstance<WeaponData>();
        sword.weaponName = "Sword";
        sword.weaponId = "sword";
        sword.description = "Heavy thrusts. Few targets, massive damage.";
        sword.attackStyle = WeaponAttackStyle.Thrust;
        sword.damage = 22f;
        sword.attackSpeed = 1f;
        sword.attackRange = 2.4f;
        sword.attackAngle = 55f;
        sword.knockbackForce = 14f;
        sword.maxTargets = 2;
        sword.canCombo = false;
        sword.damageColor = Color.red;
        sword.castName = "Overclock Lunge";
        sword.castDescription = "Dash forward and deliver a devastating strike.";
        sword.castType = WeaponCastType.ForwardDash;
        sword.castDamage = 65f;
        sword.castCooldown = 12f;
        sword.castRange = 5f;
        sword.castColor = new Color(0.5f, 0.75f, 1f);
        return sword;
    }

    public static WeaponData CreateBowWeapon()
    {
        WeaponData bow = ScriptableObject.CreateInstance<WeaponData>();
        bow.weaponName = "Syntax Bow";
        bow.weaponId = "bow";
        bow.description = "Long range shots. Keeps Errors at a safe distance.";
        bow.attackStyle = WeaponAttackStyle.Ranged;
        bow.firesProjectiles = true;
        bow.damage = 14f;
        bow.attackSpeed = 1.8f;
        bow.attackRange = 14f;
        bow.projectileSpeed = 22f;
        bow.attackAngle = 20f;
        bow.knockbackForce = 2f;
        bow.maxTargets = 1;
        bow.canCombo = false;
        bow.damageColor = new Color(0.55f, 0.95f, 0.65f);
        bow.castName = "Piercing Volley";
        bow.castDescription = "Three arrows in a tight arc.";
        bow.castType = WeaponCastType.ArcWave;
        bow.castDamage = 38f;
        bow.castCooldown = 8f;
        bow.castRange = 12f;
        bow.castColor = new Color(0.4f, 0.95f, 0.55f);
        return bow;
    }

    public static WeaponData CreateHammerWeapon()
    {
        WeaponData hammer = ScriptableObject.CreateInstance<WeaponData>();
        hammer.weaponName = "Warhammer";
        hammer.weaponId = "hammer";
        hammer.description = "Slow crushing blows. Shatters armor and crowds.";
        hammer.attackStyle = WeaponAttackStyle.Crush;
        hammer.damage = 28f;
        hammer.attackSpeed = 0.75f;
        hammer.attackRange = 2.2f;
        hammer.attackAngle = 95f;
        hammer.knockbackForce = 18f;
        hammer.maxTargets = 4;
        hammer.canCombo = false;
        hammer.damageColor = new Color(0.75f, 0.55f, 0.35f);
        hammer.castName = "Heap Slam";
        hammer.castDescription = "Slam the ground for a shockwave.";
        hammer.castType = WeaponCastType.GroundSlam;
        hammer.castDamage = 72f;
        hammer.castCooldown = 11f;
        hammer.castRange = 4.2f;
        hammer.castColor = new Color(1f, 0.45f, 0.2f);
        return hammer;
    }

    public static WeaponData CreateVolatileEdgeWeapon()
    {
        WeaponData blade = ScriptableObject.CreateInstance<WeaponData>();
        blade.weaponName = "Volatile Edge";
        blade.weaponId = "volatile_edge";
        blade.description = "A secret blade forged from thread-safe memory. Lightning-fast stabs chain into volatile bursts.";
        blade.attackStyle = WeaponAttackStyle.Thrust;
        blade.damage = 11f;
        blade.attackSpeed = 3.2f;
        blade.attackRange = 2.6f;
        blade.attackAngle = 70f;
        blade.knockbackForce = 5f;
        blade.maxTargets = 3;
        blade.canCombo = true;
        blade.comboWindow = 0.45f;
        blade.comboLength = 4;
        blade.comboDamageMultiplier = 1.15f;
        blade.damageColor = new Color(0.45f, 0.95f, 1f);
        blade.castName = "Volatile Surge";
        blade.castDescription = "Release stored thread energy. Arcs between all nearby Errors.";
        blade.castType = WeaponCastType.ArcWave;
        blade.castDamage = 48f;
        blade.castCooldown = 8.5f;
        blade.castRange = 5.5f;
        blade.castColor = new Color(0.35f, 0.9f, 1f);
        return blade;
    }

    public static GameObject CreateVolatileEdgeModel()
    {
        // A sleek single-edged combat knife with glowing electric runework
        // carved into the flat. Readable as a real blade, not a sci-fi gimmick.
        Color steel = new Color(0.82f, 0.88f, 0.96f);
        Color edge = new Color(0.95f, 0.98f, 1f);
        Color groove = new Color(0.35f, 0.88f, 1f);
        Color handle = new Color(0.12f, 0.14f, 0.18f);
        Color wrap = new Color(0.22f, 0.28f, 0.38f);

        GameObject root = new GameObject("VolatileEdgeModel");

        // Grip point (used by AlignWeaponToGrip)
        GameObject grip = new GameObject("Grip");
        grip.transform.SetParent(root.transform, false);
        grip.transform.localPosition = new Vector3(0f, 0.15f, 0f);

        // Handle – tapered cylinder
        AddWeaponPart(root.transform, "Handle", PrimitiveType.Cylinder,
            new Vector3(0f, -0.02f, 0f), new Vector3(0.04f, 0.22f, 0.04f), handle);

        // Grip wrapping bands
        AddWeaponPart(root.transform, "WrapA", PrimitiveType.Cylinder,
            new Vector3(0f, 0.06f, 0f), new Vector3(0.046f, 0.04f, 0.046f), wrap);
        AddWeaponPart(root.transform, "WrapB", PrimitiveType.Cylinder,
            new Vector3(0f, -0.06f, 0f), new Vector3(0.046f, 0.04f, 0.046f), wrap);

        // Cross-guard — thin flat bar
        AddWeaponPart(root.transform, "Guard", PrimitiveType.Cube,
            new Vector3(0f, 0.2f, 0f), new Vector3(0.18f, 0.025f, 0.04f), new Color(0.35f, 0.4f, 0.5f));
        // Guard accent nubs
        AddWeaponPart(root.transform, "GuardNubL", PrimitiveType.Cube,
            new Vector3(-0.1f, 0.2f, 0f), new Vector3(0.03f, 0.045f, 0.06f), groove);
        AddWeaponPart(root.transform, "GuardNubR", PrimitiveType.Cube,
            new Vector3(0.1f, 0.2f, 0f), new Vector3(0.03f, 0.045f, 0.06f), groove);

        // Blade spine (thick back of the blade)
        AddWeaponPart(root.transform, "Spine", PrimitiveType.Cube,
            new Vector3(-0.018f, 0.66f, 0f), new Vector3(0.025f, 0.9f, 0.016f), steel);

        // Blade flat (wider, single-edge grind)
        AddWeaponPart(root.transform, "Flat", PrimitiveType.Cube,
            new Vector3(0.02f, 0.62f, 0f), new Vector3(0.07f, 0.8f, 0.01f), steel);

        // Edge chamfer (bright edge line)
        AddWeaponPart(root.transform, "Edge", PrimitiveType.Cube,
            new Vector3(0.056f, 0.6f, 0f), new Vector3(0.012f, 0.76f, 0.008f), edge,
            Quaternion.Euler(0f, 0f, 2f));

        // Blade fuller groove — thin glowing inset
        AddWeaponPart(root.transform, "Fuller", PrimitiveType.Cube,
            new Vector3(-0.005f, 0.58f, 0f), new Vector3(0.012f, 0.65f, 0.006f), groove);

        // Blade tip
        AddWeaponPart(root.transform, "Tip", PrimitiveType.Cube,
            new Vector3(0.01f, 1.09f, 0f), new Vector3(0.03f, 0.09f, 0.01f),
            edge, Quaternion.Euler(0f, 0f, -12f));

        // Muzzle at the tip for projectile spawning
        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(root.transform, false);
        muzzle.transform.localPosition = new Vector3(0f, 1.14f, 0f);

        return root;
    }

    public static GameObject CreateBowModel()
    {
        // Recurve bow with proper limb curvature, distinct riser, and visible string.
        Color riser = new Color(0.2f, 0.14f, 0.08f);
        Color limb = new Color(0.45f, 0.3f, 0.16f);
        Color limbDark = new Color(0.3f, 0.2f, 0.1f);
        Color limb2 = new Color(0.38f, 0.25f, 0.12f);
        Color strCol = new Color(0.92f, 0.94f, 0.96f);
        Color accent = new Color(0.55f, 0.42f, 0.28f);

        GameObject root = new GameObject("BowModel");

        // Grip — the hold point sits at riser centre
        GameObject grip = new GameObject("Grip");
        grip.transform.SetParent(root.transform, false);
        grip.transform.localPosition = new Vector3(0f, 0.24f, 0f);

        // Riser (central handle block with slight front curve)
        AddWeaponPart(root.transform, "Riser", PrimitiveType.Cube,
            new Vector3(0f, 0.24f, 0f), new Vector3(0.06f, 0.28f, 0.045f), riser);
        AddWeaponPart(root.transform, "RiserCurve", PrimitiveType.Cube,
            new Vector3(0f, 0.24f, 0.02f), new Vector3(0.04f, 0.2f, 0.03f), accent);
        // Arrow shelf
        AddWeaponPart(root.transform, "Shelf", PrimitiveType.Cube,
            new Vector3(0.042f, 0.3f, 0.01f), new Vector3(0.022f, 0.012f, 0.055f), new Color(0.5f, 0.5f, 0.55f));

        // ── Upper limb (three-segment recurve sweep) ─────────────────────────────
        AddWeaponPart(root.transform, "UpperBase", PrimitiveType.Cube,
            new Vector3(0f, 0.44f, 0f), new Vector3(0.048f, 0.22f, 0.038f), limb);
        AddWeaponPart(root.transform, "UpperMid", PrimitiveType.Cube,
            new Vector3(0f, 0.65f, -0.02f), new Vector3(0.04f, 0.26f, 0.032f), limb2,
            Quaternion.Euler(-8f, 0f, -6f));
        AddWeaponPart(root.transform, "UpperFlex", PrimitiveType.Cube,
            new Vector3(0f, 0.86f, -0.06f), new Vector3(0.032f, 0.24f, 0.025f), limbDark,
            Quaternion.Euler(-18f, 0f, -12f));
        // Recurve tip (curves back forward = the defining recurve shape)
        AddWeaponPart(root.transform, "UpperTip", PrimitiveType.Cube,
            new Vector3(0f, 1.02f, -0.02f), new Vector3(0.025f, 0.14f, 0.022f), limbDark,
            Quaternion.Euler(10f, 0f, -18f));

        // ── Lower limb ────────────────────────────────────────────────────────────
        AddWeaponPart(root.transform, "LowerBase", PrimitiveType.Cube,
            new Vector3(0f, 0.06f, 0f), new Vector3(0.048f, 0.2f, 0.038f), limb);
        AddWeaponPart(root.transform, "LowerMid", PrimitiveType.Cube,
            new Vector3(0f, -0.14f, -0.02f), new Vector3(0.04f, 0.22f, 0.032f), limb2,
            Quaternion.Euler(8f, 0f, 6f));
        AddWeaponPart(root.transform, "LowerFlex", PrimitiveType.Cube,
            new Vector3(0f, -0.34f, -0.06f), new Vector3(0.032f, 0.2f, 0.025f), limbDark,
            Quaternion.Euler(18f, 0f, 12f));
        AddWeaponPart(root.transform, "LowerTip", PrimitiveType.Cube,
            new Vector3(0f, -0.48f, -0.02f), new Vector3(0.025f, 0.12f, 0.022f), limbDark,
            Quaternion.Euler(-10f, 0f, 18f));

        // Bowstring — single thin cylinder connecting tip to tip
        AddWeaponPart(root.transform, "StringUpper", PrimitiveType.Cube,
            new Vector3(0.008f, 0.7f, -0.065f), new Vector3(0.006f, 0.72f, 0.006f), strCol,
            Quaternion.Euler(-5f, 0f, 0f));
        AddWeaponPart(root.transform, "StringLower", PrimitiveType.Cube,
            new Vector3(0.008f, -0.12f, -0.065f), new Vector3(0.006f, 0.6f, 0.006f), strCol,
            Quaternion.Euler(5f, 0f, 0f));

        // Muzzle — where arrows spawn
        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(root.transform, false);
        muzzle.transform.localPosition = new Vector3(0.05f, 0.32f, 0.22f);

        return root;
    }

    public static GameObject CreateScytheModel()
    {
        // War-scythe with a long haft, prominent blade socket, and a wide
        // sweeping blade that reads clearly at game camera distance.
        Color blade = new Color(0.78f, 0.84f, 0.92f);
        Color bladeEdge = new Color(0.96f, 0.98f, 1f);
        Color haft = new Color(0.3f, 0.2f, 0.1f);
        Color dark = new Color(0.22f, 0.15f, 0.08f);
        Color wrap = new Color(0.38f, 0.28f, 0.18f);
        Color socket = new Color(0.42f, 0.45f, 0.52f);

        GameObject root = new GameObject("ScytheModel");

        // Grip point at lower quarter of haft
        GameObject grip = new GameObject("Grip");
        grip.transform.SetParent(root.transform, false);
        grip.transform.localPosition = new Vector3(0f, 0.22f, 0f);

        // ── Haft ─────────────────────────────────────────────────────────────────
        // Lower butt cap
        AddWeaponPart(root.transform, "ButtCap", PrimitiveType.Cylinder,
            new Vector3(0f, -0.38f, 0f), new Vector3(0.045f, 0.04f, 0.045f), socket);
        // Main haft — three segments for slight taper illusion
        AddWeaponPart(root.transform, "HaftLow", PrimitiveType.Cylinder,
            new Vector3(0f, -0.12f, 0f), new Vector3(0.04f, 0.28f, 0.04f), haft);
        AddWeaponPart(root.transform, "HaftMid", PrimitiveType.Cylinder,
            new Vector3(0f, 0.24f, 0f), new Vector3(0.038f, 0.38f, 0.038f), haft);
        AddWeaponPart(root.transform, "HaftUpper", PrimitiveType.Cylinder,
            new Vector3(0f, 0.62f, 0f), new Vector3(0.034f, 0.32f, 0.034f), dark);
        // Grip wrap bands
        AddWeaponPart(root.transform, "WrapA", PrimitiveType.Cylinder,
            new Vector3(0f, 0.18f, 0f), new Vector3(0.048f, 0.04f, 0.048f), wrap);
        AddWeaponPart(root.transform, "WrapB", PrimitiveType.Cylinder,
            new Vector3(0f, 0.28f, 0f), new Vector3(0.048f, 0.03f, 0.048f), wrap);

        // ── Blade socket / collar ─────────────────────────────────────────────────
        AddWeaponPart(root.transform, "Socket", PrimitiveType.Cylinder,
            new Vector3(0f, 0.78f, 0f), new Vector3(0.06f, 0.06f, 0.06f), socket);
        // Blade alignment arm (angles blade outward from haft top)
        AddWeaponPart(root.transform, "BladeArm", PrimitiveType.Cube,
            new Vector3(0.1f, 0.82f, 0f), new Vector3(0.12f, 0.04f, 0.04f), socket);

        // ── Blade — large sweeping curve in 5 segments ────────────────────────────
        // Segment 1: blade base rising from socket
        AddWeaponPart(root.transform, "BladeBase", PrimitiveType.Cube,
            new Vector3(0.2f, 0.88f, 0f), new Vector3(0.06f, 0.24f, 0.018f), blade,
            Quaternion.Euler(0f, 0f, -22f));
        // Segment 2: upper sweep outward
        AddWeaponPart(root.transform, "BladeSweep", PrimitiveType.Cube,
            new Vector3(0.38f, 0.98f, 0f), new Vector3(0.055f, 0.3f, 0.015f), blade,
            Quaternion.Euler(0f, 0f, -44f));
        // Segment 3: arc tip curving downward
        AddWeaponPart(root.transform, "BladeArc", PrimitiveType.Cube,
            new Vector3(0.54f, 0.9f, 0f), new Vector3(0.05f, 0.28f, 0.012f), blade,
            Quaternion.Euler(0f, 0f, -68f));
        // Segment 4: inner-edge drop
        AddWeaponPart(root.transform, "BladeInner", PrimitiveType.Cube,
            new Vector3(0.64f, 0.72f, 0f), new Vector3(0.04f, 0.24f, 0.01f), blade,
            Quaternion.Euler(0f, 0f, -90f));
        // Segment 5: hooked tip
        AddWeaponPart(root.transform, "BladeTip", PrimitiveType.Cube,
            new Vector3(0.62f, 0.58f, 0f), new Vector3(0.035f, 0.16f, 0.01f), bladeEdge,
            Quaternion.Euler(0f, 0f, -112f));

        // Sharpened edge highlight
        AddWeaponPart(root.transform, "EdgeFlash", PrimitiveType.Cube,
            new Vector3(0.46f, 0.93f, 0f), new Vector3(0.008f, 0.42f, 0.006f), bladeEdge,
            Quaternion.Euler(0f, 0f, -55f));

        return root;
    }

    public static GameObject CreateSwordModel()
    {
        Color blade = new Color(0.88f, 0.9f, 0.98f);
        Color guard = new Color(0.45f, 0.48f, 0.55f);

        GameObject root = new GameObject("SwordModel");

        GameObject grip = new GameObject("Grip");
        grip.transform.SetParent(root.transform, false);
        grip.transform.localPosition = new Vector3(0f, 0.18f, 0f);

        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handle.transform.SetParent(root.transform);
        handle.transform.localScale = new Vector3(0.05f, 0.22f, 0.05f);
        handle.transform.localPosition = Vector3.zero;
        Object.Destroy(handle.GetComponent<Collider>());
        handle.GetComponent<Renderer>().material.color = new Color(0.2f, 0.14f, 0.1f);

        GameObject cross = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cross.transform.SetParent(root.transform);
        cross.transform.localScale = new Vector3(0.18f, 0.03f, 0.05f);
        cross.transform.localPosition = new Vector3(0f, 0.2f, 0f);
        Object.Destroy(cross.GetComponent<Collider>());
        cross.GetComponent<Renderer>().material.color = guard;

        GameObject bladeMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bladeMesh.transform.SetParent(root.transform);
        bladeMesh.transform.localScale = new Vector3(0.06f, 0.82f, 0.025f);
        bladeMesh.transform.localPosition = new Vector3(0f, 0.62f, 0f);
        Object.Destroy(bladeMesh.GetComponent<Collider>());
        bladeMesh.GetComponent<Renderer>().material.color = blade;

        return root;
    }

    public static GameObject CreateHammerModel()
    {
        Color head = new Color(0.5f, 0.42f, 0.36f);
        Color haft = new Color(0.3f, 0.22f, 0.16f);

        GameObject root = new GameObject("HammerModel");

        GameObject grip = new GameObject("Grip");
        grip.transform.SetParent(root.transform, false);
        grip.transform.localPosition = new Vector3(0f, 0.15f, 0f);

        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handle.transform.SetParent(root.transform);
        handle.transform.localScale = new Vector3(0.05f, 0.45f, 0.05f);
        handle.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        Object.Destroy(handle.GetComponent<Collider>());
        handle.GetComponent<Renderer>().material.color = haft;

        GameObject headMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
        headMesh.transform.SetParent(root.transform);
        headMesh.transform.localScale = new Vector3(0.2f, 0.14f, 0.14f);
        headMesh.transform.localPosition = new Vector3(0f, 0.42f, 0f);
        Object.Destroy(headMesh.GetComponent<Collider>());
        headMesh.GetComponent<Renderer>().material.color = head;

        return root;
    }

    public static GameObject CreateSimpleWeaponModel(Color bladeColor, float bladeLength = 0.8f)
    {
        GameObject root = new GameObject("WeaponModel");

        GameObject grip = new GameObject("Grip");
        grip.transform.SetParent(root.transform, false);
        grip.transform.localPosition = new Vector3(0f, 0.25f, 0f);

        AddWeaponPart(root.transform, "Handle", PrimitiveType.Cylinder,
            Vector3.zero, new Vector3(0.05f, 0.5f, 0.05f), new Color(0.2f, 0.14f, 0.1f));
        AddWeaponPart(root.transform, "Blade", PrimitiveType.Cube,
            new Vector3(0f, 0.65f, 0f), new Vector3(0.08f, bladeLength, 0.04f), bladeColor);

        return root;
    }

    private static void AddWeaponPart(Transform parent, string name, PrimitiveType type, Vector3 localPos,
        Vector3 scale, Color color, Quaternion? rotation = null)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;
        if (rotation.HasValue)
            part.transform.localRotation = rotation.Value;
        Object.Destroy(part.GetComponent<Collider>());
        part.GetComponent<Renderer>().material.color = color;
    }

    private static ItemData CreateItem(string name, ItemRarity rarity, string flavor, string mechanical,
        string concept, string source, ItemEffect effect, int price)
    {
        ItemData item = ScriptableObject.CreateInstance<ItemData>();
        item.itemName = name;
        item.rarity = rarity;
        item.flavorDescription = flavor;
        item.mechanicalDescription = mechanical;
        item.javaConceptSummary = concept;
        item.academicSource = source;
        item.effect = effect;
        item.shopPrice = price;
        return item;
    }

    private static DialogueSequence CreateDialogue(string triggerId, string name, Color speakerColor,
        (string speaker, string line)[] lines)
    {
        DialogueSequence seq = ScriptableObject.CreateInstance<DialogueSequence>();
        seq.triggerID = triggerId;
        seq.sequenceName = name;
        seq.lines = new DialogueLine[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            seq.lines[i] = new DialogueLine
            {
                speakerName = lines[i].speaker,
                speakerColor = speakerColor,
                lineText = lines[i].line
            };
        }
        return seq;
    }

    private static CodexEntry CreateCodex(string id, string title, string body, string code, string source, string extended = null)
    {
        CodexEntry entry = ScriptableObject.CreateInstance<CodexEntry>();
        entry.unlockID = id;
        entry.title = title;
        entry.body = body;
        entry.extendedDetail = string.IsNullOrEmpty(extended) ? body : extended;
        entry.codeSample = code;
        entry.source = source;
        entry.unlocked = false;
        return entry;
    }

    private static QuizData[] CreateDefaultQuizzes()
    {
        return new[]
        {
            // ── Act 1 ──────────────────────────────────────────────────────────────
            CreateQuiz("quiz_nullpointer",
                "Before I let you through. What does a NullPointerException mean?",
                new[]
                {
                    "The program tried to use a reference that was not pointing at any object.",
                    "The computer ran out of memory.",
                    "The program ran too slowly.",
                    "A number was divided by zero."
                },
                0,
                "Yes. A reference with no object behind it. You have been paying attention.",
                "Not quite yet. A NullPointerException happens when code tries to use a reference that points at nothing. Check for null before you use a reference you did not create yourself.",
                "Reward: +100 score"),
            CreateQuiz("quiz_stackoverflow",
                "A method that calls itself. What stops it from running forever?",
                new[]
                {
                    "A base case, a condition that ends the recursion.",
                    "Nothing, recursion always stops on its own.",
                    "The garbage collector cleans it up.",
                    "A faster computer."
                },
                0,
                "Exactly. The base case. Without it the stack fills and falls.",
                "Not quite yet. A recursive method needs a base case where it stops calling itself. Miss it and the stack fills until it overflows.",
                "Reward: +8 HP and +150 score"),
            CreateQuiz("quiz_outofmemory",
                "Java cleans up memory with the garbage collector. So why can a program still run out of memory?",
                new[]
                {
                    "Because the collector cannot remove objects the program still holds a reference to.",
                    "Because the garbage collector does not exist in Java.",
                    "Because you must always free memory by hand in Java.",
                    "Because memory leaks are impossible in Java."
                },
                0,
                "Right. The collector only takes what nothing points at. Hold a reference too long and it is stuck.",
                "Not quite yet. If your code keeps a reference to something it is done with, the collector leaves it alone and memory climbs.",
                "Reward: +120 score"),
            CreateQuiz("quiz_concurrentmod",
                "You are looping through a list and you remove an item in the middle of the loop. What happens?",
                new[]
                {
                    "Java throws a ConcurrentModificationException, because the list changed while being read.",
                    "The item is removed and the loop continues normally.",
                    "The whole list is deleted.",
                    "Nothing, this is always safe."
                },
                0,
                "Yes. You changed the thing you were reading, and Java caught you. Read and change separately.",
                "Not quite yet. Changing a list while a loop reads it throws ConcurrentModificationException. Never change a collection in the middle of reading it.",
                "Reward: +200 score"),

            // ── Act 2 ──────────────────────────────────────────────────────────────
            CreateQuiz("quiz_classcast",
                "You store a String in an Object variable and then cast it to Integer. What happens?",
                new[]
                {
                    "A ClassCastException is thrown at runtime because String is not an Integer.",
                    "The String is automatically converted to an Integer.",
                    "The compiler rejects the cast before the program runs.",
                    "The cast succeeds and returns 0."
                },
                0,
                "Correct. The runtime knows the actual type and rejects the incompatible cast.",
                "Not quite. String is not a subtype of Integer. The JVM throws ClassCastException at the point of the cast. Use instanceof before downcasting.",
                "Reward: +150 score"),
            CreateQuiz("quiz_arrayindex",
                "An array is declared as int[] values = new int[5]. Which index access throws ArrayIndexOutOfBoundsException?",
                new[]
                {
                    "values[5]",
                    "values[0]",
                    "values[4]",
                    "values[2]"
                },
                0,
                "Right. Valid indices are 0 through 4. Index 5 is one past the end.",
                "Not quite. Arrays of length 5 have indices 0, 1, 2, 3, and 4. Index 5 is out of bounds.",
                "Reward: +120 score"),
            CreateQuiz("quiz_illegalstate",
                "You call Iterator.remove() without calling next() first. What is thrown?",
                new[]
                {
                    "IllegalStateException, because the iterator is not in a valid state for remove.",
                    "NullPointerException, because there is no current element.",
                    "ConcurrentModificationException, because the collection changed.",
                    "ArrayIndexOutOfBoundsException."
                },
                0,
                "Correct. The iterator requires a preceding next() call before remove() is valid.",
                "Not quite. Calling remove() without a prior next() violates the iterator contract and throws IllegalStateException.",
                "Reward: +150 score"),
            CreateQuiz("quiz_deadlock",
                "Thread A holds Lock 1 and waits for Lock 2. Thread B holds Lock 2 and waits for Lock 1. What is this called?",
                new[]
                {
                    "Deadlock, a circular wait where neither thread can proceed.",
                    "A race condition.",
                    "Starvation, where one thread is permanently denied access.",
                    "A memory leak."
                },
                0,
                "Exactly. Circular waiting with no release is the definition of deadlock.",
                "Not quite. When two threads each hold a lock the other needs and neither releases, they deadlock. Consistent lock ordering prevents this.",
                "Reward: +200 score"),

            // ── Act 3 ──────────────────────────────────────────────────────────────
            CreateQuiz("quiz_racecondition",
                "Two threads both execute counter++ on a shared int without synchronisation. What is the risk?",
                new[]
                {
                    "A race condition, because the read-increment-write sequence is not atomic.",
                    "Nothing, Java integers are thread-safe by default.",
                    "StackOverflowError, because the threads compete for stack space.",
                    "A NullPointerException."
                },
                0,
                "Correct. counter++ is three operations. Without synchronisation two threads can interleave them and lose updates.",
                "Not quite. Primitive operations like counter++ are not atomic. Two threads can both read the same value, increment it, and write the same result. Use AtomicInteger or synchronized.",
                "Reward: +175 score"),
            CreateQuiz("quiz_bufferoverflow",
                "How does Java protect against buffer overflows compared to languages like C?",
                new[]
                {
                    "Java checks every array access at runtime and throws ArrayIndexOutOfBoundsException on invalid indices.",
                    "Java uses the same manual bounds checking as C.",
                    "Java allocates extra padding after every array.",
                    "Buffer overflows are impossible in all programming languages."
                },
                0,
                "Correct. The JVM bounds-checks every array access, preventing silent memory corruption.",
                "Not quite. Java's runtime enforces array bounds, stopping out-of-bounds writes that would corrupt adjacent memory in C. JNI native code must still bound-check manually.",
                "Reward: +150 score"),
            CreateQuiz("quiz_unsupportedoperation",
                "You call add() on the list returned by List.of(\"a\", \"b\"). What happens?",
                new[]
                {
                    "UnsupportedOperationException is thrown because the list is immutable.",
                    "The element is added normally.",
                    "The list returns null.",
                    "A new mutable copy is returned with the element added."
                },
                0,
                "Right. List.of() creates an unmodifiable list. Structural modifications throw UnsupportedOperationException.",
                "Not quite. List.of(), Map.of(), and Collections.unmodifiableList() all return views that throw UnsupportedOperationException on add, remove, or set.",
                "Reward: +150 score"),
            CreateQuiz("quiz_securityexception",
                "What does SecurityException indicate in Java?",
                new[]
                {
                    "A security policy blocked an attempted privileged operation.",
                    "A null reference was accessed.",
                    "An array index was out of bounds.",
                    "A thread tried to acquire a lock it already holds."
                },
                0,
                "Correct. The security manager intercepted a forbidden operation and threw SecurityException.",
                "Not quite. SecurityException signals that a security policy denied an operation such as reading system properties, opening sockets, or using reflection on private members.",
                "Reward: +175 score")
        };
    }

    private static QuizData CreateQuiz(string id, string question, string[] options, int correctIndex,
        string correctFeedback, string wrongFeedback, string reward)
    {
        QuizData quiz = ScriptableObject.CreateInstance<QuizData>();
        quiz.quizId = id;
        quiz.speakerName = "Barbara Liskov";
        quiz.speakerColor = new Color(0.85f, 0.65f, 1f);
        quiz.question = question;
        quiz.options = options;
        quiz.correctIndex = correctIndex;
        quiz.correctFeedback = correctFeedback;
        quiz.wrongFeedback = wrongFeedback;
        quiz.rewardDescription = reward;
        return quiz;
    }
}

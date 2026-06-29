// Random ambient lines for hub NPCs keyed by character ID.
using System.Collections.Generic;
using UnityEngine;

public static class NpcDialoguePools
{
    private static readonly Dictionary<string, List<(Color color, string[] lines)>> pools = new();

    static NpcDialoguePools()
    {
        Register("gosling", new Color(0.6f, 0.85f, 1f), new[]
        {
            new[] { "I named Java after coffee. The team had to call it something, and we were drinking a lot of it." },
            new[] { "I grew up on a farm in Alberta. Nobody there talked about programming. I just found it fascinating on my own." },
            new[] { "When I designed Java, I wanted something you could write once and run anywhere. That idea still guides me." },
            new[] { "I have a habit of carrying a pocket knife everywhere. Useful tool. Good metaphor for keeping the right tool handy." },
            new[] { "People ask if I regret the null reference. I say: we're all human, and we build things that outlive our first intentions." }
        });

        Register("bloch", new Color(1f, 0.75f, 0.4f), new[]
        {
            new[] { "I wrote Effective Java because I kept seeing the same mistakes in production code. The book is me venting, politely." },
            new[] { "I spent years at Sun and later Google. Best lesson: APIs are user interfaces for programmers. Design them with care." },
            new[] { "I collect maps. Old ones especially. A good map tells you where you are. Documentation should do the same for code." },
            new[] { "I tell students: if a number appears in your code with no name, give it one. Future-you will send thanks." },
            new[] { "Immutability is my favorite hobby horse. Shared mutable state is where bugs go to throw parties." }
        });

        Register("liskov", new Color(0.85f, 0.65f, 1f), new[]
        {
            new[] { "I introduced the Liskov Substitution Principle because subtypes should behave like their supertypes. No surprises." },
            new[] { "I was one of the first women in the US to earn a PhD in computer science. The field changed; it still has room to grow." },
            new[] { "I led CLU, an early language with data abstraction. Many ideas there still show up in modern languages." },
            new[] { "I enjoy a good proof. Code is a kind of proof that your idea works under real inputs." },
            new[] { "Practice the quizzes you've discovered. Understanding beats memorization every time." }
        });
    }

    private static void Register(string npcId, Color color, string[][] lineSets)
    {
        var list = new List<(Color, string[])>();
        foreach (string[] lines in lineSets)
            list.Add((color, lines));
        pools[npcId] = list;
    }

    public static DialogueSequence GetNextSequence(string npcId, string speakerName)
    {
        if (!pools.TryGetValue(npcId, out var pool) || pool.Count == 0)
            return null;

        int index = MetaProgressSave.GetNpcDialogueIndex(npcId) % pool.Count;
        var entry = pool[index];
        MetaProgressSave.AdvanceNpcDialogueIndex(npcId, pool.Count);

        DialogueSequence seq = ScriptableObject.CreateInstance<DialogueSequence>();
        seq.triggerID = $"hub_{npcId}_{index}";
        seq.sequenceName = $"{speakerName} / Hub";
        seq.lines = new DialogueLine[entry.Item2.Length];
        for (int i = 0; i < entry.Item2.Length; i++)
        {
            seq.lines[i] = new DialogueLine
            {
                speakerName = speakerName,
                speakerColor = entry.Item1,
                lineText = entry.Item2[i]
            };
        }

        return seq;
    }

    public static DialogueSequence GetSequenceByTriggerId(string triggerId)
    {
        if (string.IsNullOrEmpty(triggerId) || !triggerId.StartsWith("hub_"))
            return null;

        string remainder = triggerId.Substring(4);
        int lastUnderscore = remainder.LastIndexOf('_');
        if (lastUnderscore <= 0)
            return null;

        string npcId = remainder.Substring(0, lastUnderscore);
        if (!int.TryParse(remainder.Substring(lastUnderscore + 1), out int index))
            return null;

        if (!pools.TryGetValue(npcId, out var pool) || index < 0 || index >= pool.Count)
            return null;

        var entry = pool[index];
        DialogueSequence seq = ScriptableObject.CreateInstance<DialogueSequence>();
        seq.triggerID = triggerId;
        seq.sequenceName = $"{npcId} / Hub";
        seq.lines = new DialogueLine[entry.Item2.Length];
        for (int i = 0; i < entry.Item2.Length; i++)
        {
            seq.lines[i] = new DialogueLine
            {
                speakerName = npcId,
                speakerColor = entry.Item1,
                lineText = entry.Item2[i]
            };
        }

        return seq;
    }

    public static DialogueSequence TryGetBossDialogue(string npcId, string speakerName)
    {
        string[] bossOrder = { "boss_java", "boss_jvm", "boss_garbagecollector" };
        foreach (string bossId in bossOrder)
        {
            if (!MetaProgressSave.HasDefeatedBoss(bossId)) continue;

            NpcBossDialogueData data = GameDataLoader.GetBossDialogue(bossId, false);
            if (data?.npcLines == null) continue;

            foreach (NpcBossLine line in data.npcLines)
            {
                if (line.npcId != npcId) continue;
                bool first = !MetaProgressSave.HasShownBossHubDialogue($"{bossId}_{npcId}");
                string text = first ? line.firstVisitLine : line.returnLine;
                if (first) MetaProgressSave.MarkHubVisitAfterBoss($"{bossId}_{npcId}");

                DialogueSequence seq = ScriptableObject.CreateInstance<DialogueSequence>();
                seq.triggerID = $"hub_boss_{bossId}_{npcId}";
                seq.sequenceName = $"{speakerName} / Boss";
                seq.lines = new[]
                {
                    new DialogueLine
                    {
                        speakerName = speakerName,
                        speakerColor = npcId switch
                        {
                            "bloch" => new Color(1f, 0.75f, 0.4f),
                            "liskov" => new Color(0.85f, 0.65f, 1f),
                            _ => new Color(0.6f, 0.85f, 1f)
                        },
                        lineText = text
                    }
                };
                return seq;
            }
        }
        return null;
    }
}

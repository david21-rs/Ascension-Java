// Static catalog of all Java minigame challenges by difficulty.
using System.Collections.Generic;

public static class JavaMinigameLibrary
{
    public static readonly JavaMinigameChallenge[] All;

    static JavaMinigameLibrary()
    {
        var list = new List<JavaMinigameChallenge>();
        list.AddRange(VeryEasy());
        list.AddRange(Easy());
        list.AddRange(Medium());
        list.AddRange(MediumHard());
        All = list.ToArray();
    }

    public static IEnumerable<JavaMinigameChallenge> GetByDifficulty(MinigameDifficulty difficulty)
    {
        foreach (JavaMinigameChallenge challenge in All)
        {
            if (challenge.difficulty == difficulty)
                yield return challenge;
        }
    }

    public static JavaMinigameChallenge GetById(string id)
    {
        foreach (JavaMinigameChallenge challenge in All)
        {
            if (challenge.id == id)
                return challenge;
        }

        return null;
    }

    private static IEnumerable<JavaMinigameChallenge> VeryEasy()
    {
        yield return Challenge(
            "ve_print_hello",
            MinigameDifficulty.VeryEasy,
            MinigameType.PredictOutput,
            "Hello, World",
            "public class Main {\n  public static void main(String[] args) {\n    System.out.println(\"Hello\");\n  }\n}",
            "What prints to the console?",
            new[] { "Hello", "main", "args", "Nothing" },
            0,
            "Correct. println writes the string exactly as given.",
            "println prints the string inside the parentheses.",
            5);

        yield return Challenge(
            "ve_int_add",
            MinigameDifficulty.VeryEasy,
            MinigameType.FillBlank,
            "Integer Sum",
            "int a = 4;\nint b = 3;\nint sum = a ___ b;",
            "Which operator adds two integers?",
            new[] { "+", "-", "*", "/" },
            0,
            "Right. + is the addition operator.",
            "Addition uses the plus operator between operands.",
            5);

        yield return Challenge(
            "ve_string_len",
            MinigameDifficulty.VeryEasy,
            MinigameType.PredictOutput,
            "String Length",
            "String name = \"Java\";\nSystem.out.println(name.length());",
            "What number is printed?",
            new[] { "4", "Java", "0", "Error" },
            0,
            "Correct. \"Java\" has four characters.",
            "length() returns the number of characters in the string.",
            6);
    }

    private static IEnumerable<JavaMinigameChallenge> Easy()
    {
        yield return Challenge(
            "easy_for_loop",
            MinigameDifficulty.Easy,
            MinigameType.FillBlank,
            "For Loop Header",
            "for (int i = 0; i ___ 5; i++) {\n  System.out.print(i);\n}",
            "Which comparison prints 0 through 4?",
            new[] { "<", "<=", ">", "==" },
            0,
            "Nice. i < 5 stops when i reaches 5.",
            "Use < 5 to run while i is 0,1,2,3,4.",
            8);

        yield return Challenge(
            "easy_array_bounds",
            MinigameDifficulty.Easy,
            MinigameType.SpotBug,
            "Off-By-One",
            "1) int[] nums = {10, 20, 30};\n2) for (int i = 0; i <= nums.length; i++)\n3)   System.out.println(nums[i]);",
            "Which line causes ArrayIndexOutOfBoundsException?",
            new[] { "Line 2", "Line 3", "Line 1", "No bug" },
            1,
            "Correct. Line 3 reads past the last index when i == length.",
            "Valid indices are 0 .. length-1. i <= length goes one too far.",
            8);

        yield return Challenge(
            "easy_boolean",
            MinigameDifficulty.Easy,
            MinigameType.PredictOutput,
            "Boolean Logic",
            "boolean ready = true;\nboolean paused = false;\nSystem.out.println(ready && !paused);",
            "What is printed?",
            new[] { "true", "false", "0", "null" },
            0,
            "Right. ready is true and paused is false, so the expression is true.",
            "&& needs both sides true. !paused is true here.",
            9);
    }

    private static IEnumerable<JavaMinigameChallenge> Medium()
    {
        yield return Challenge(
            "med_null_check",
            MinigameDifficulty.Medium,
            MinigameType.FillBlank,
            "Null Safety",
            "String user = getUser();\nif (user ___ null) {\n  greet(user);\n}",
            "Which check avoids NullPointerException?",
            new[] { "!=", "==", "=", ">" },
            0,
            "Correct. Only call greet when user is not null.",
            "Compare with != null before dereferencing.",
            12);

        yield return Challenge(
            "med_recursion",
            MinigameDifficulty.Medium,
            MinigameType.PredictOutput,
            "Recursion Trace",
            "static int f(int n) {\n  if (n <= 1) return 1;\n  return n * f(n - 1);\n}\nSystem.out.println(f(4));",
            "What value prints? (factorial of 4)",
            new[] { "24", "10", "4", "120" },
            0,
            "Correct. 4! = 24.",
            "f(4) = 4 * 3 * 2 * 1 = 24.",
            12);

        yield return Challenge(
            "med_override",
            MinigameDifficulty.Medium,
            MinigameType.SpotBug,
            "Missing @Override",
            "1) class Animal { void speak() { print(\"?\"); } }\n2) class Dog extends Animal {\n3)   void speak() { print(\"woof\"); }\n4) }\n5) Animal pet = new Dog();\n6) pet.speak();",
            "What prints from line 6?",
            new[] { "woof", "?", "Compile error", "Runtime crash" },
            0,
            "Right. Dynamic dispatch calls Dog.speak().",
            "The runtime type is Dog, so the overridden method runs.",
            13);
    }

    private static IEnumerable<JavaMinigameChallenge> MediumHard()
    {
        yield return Challenge(
            "mh_volatile",
            MinigameDifficulty.MediumHard,
            MinigameType.FillBlank,
            "Thread Visibility",
            "class Worker {\n  ___ boolean stopFlag;\n  void run() { while (!stopFlag) { work(); } }\n}",
            "Which keyword ensures another thread sees stopFlag updates immediately?",
            new[] { "volatile", "static", "final", "private" },
            0,
            "Excellent. volatile publishes writes across threads.",
            "volatile gives visibility guarantees between threads.",
            18,
            true);

        yield return Challenge(
            "mh_concurrent_mod",
            MinigameDifficulty.MediumHard,
            MinigameType.SpotBug,
            "Iterator Trap",
            "1) List<String> items = new ArrayList<>();\n2) items.add(\"A\"); items.add(\"B\");\n3) for (String s : items) {\n4)   if (s.equals(\"A\")) items.remove(s);\n5) }",
            "What happens when this runs?",
            new[] { "ConcurrentModificationException", "Removes A safely", "Infinite loop", "Prints AB" },
            0,
            "Correct. You cannot structurally modify a list during enhanced for.",
            "Use Iterator.remove() or removeIf instead of removing during iteration.",
            18,
            true);

        yield return Challenge(
            "mh_generics",
            MinigameDifficulty.MediumHard,
            MinigameType.FillBlank,
            "Generic Bound",
            "public static <T ___ Comparable<T>> T max(T a, T b) {\n  return a.compareTo(b) >= 0 ? a : b;\n}",
            "Which keyword requires T to implement Comparable?",
            new[] { "extends", "implements", "super", "instanceof" },
            0,
            "Right. <T extends Comparable<T>> is the standard bound.",
            "Generic upper bounds use extends.",
            20,
            true);

        yield return Challenge(
            "mh_stream",
            MinigameDifficulty.MediumHard,
            MinigameType.PredictOutput,
            "Stream Pipeline",
            "List<Integer> nums = List.of(1,2,3,4);\nint sum = nums.stream()\n  .filter(n -> n % 2 == 0)\n  .mapToInt(n -> n)\n  .sum();\nSystem.out.println(sum);",
            "What sum is printed?",
            new[] { "6", "10", "4", "2" },
            0,
            "Correct. Even values are 2 and 4, sum = 6.",
            "filter keeps evens: 2 and 4. Their sum is 6.",
            20,
            true);
    }

    private static JavaMinigameChallenge Challenge(
        string id,
        MinigameDifficulty difficulty,
        MinigameType type,
        string title,
        string code,
        string question,
        string[] options,
        int correctIndex,
        string success,
        string fail,
        int reward,
        bool secretProgress = false)
    {
        return new JavaMinigameChallenge
        {
            id = id,
            difficulty = difficulty,
            type = type,
            title = title,
            codeSnippet = code,
            question = question,
            options = options,
            correctIndex = correctIndex,
            successFeedback = success,
            failFeedback = fail,
            fragmentReward = reward,
            grantsSecretProgress = secretProgress
        };
    }
}

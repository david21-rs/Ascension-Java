// Room variant that blocks the north exit until its quiz is completed.
using UnityEngine;
using UnityEngine.InputSystem;

public class QuizRoom : MonoBehaviour
{
    [SerializeField] private string quizId;
    [SerializeField] private GameObject northDoorBlocker;

    private Room room;
    private bool quizCompleted;

    public string QuizId => quizId;
    public bool IsQuizCompleted => quizCompleted;
    public Room Room => room;

    public void Configure(string id, Room linkedRoom, GameObject northBlocker)
    {
        quizId = id;
        room = linkedRoom;
        northDoorBlocker = northBlocker;
        if (!string.IsNullOrEmpty(quizId))
            MetaProgressSave.DiscoverQuiz(quizId);
    }

    void Update()
    {
        if (quizCompleted) return;
        if (!GameplayStateManager.CanControlPlayer()) return;
        if (QuizManager.Instance != null && QuizManager.Instance.IsPlaying) return;
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        QuizManager.Instance?.SkipQuizRoom(this);
    }

    public void MarkQuizCompleted()
    {
        if (quizCompleted) return;
        quizCompleted = true;

        if (northDoorBlocker != null)
        {
            Collider col = northDoorBlocker.GetComponent<Collider>();
            if (col != null)
                col.enabled = false;
            northDoorBlocker.SetActive(false);
        }

        if (room != null)
            room.MarkClearedForTransition();
    }
}

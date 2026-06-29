// Interface for applying brief stun locks on movement.
public interface IStunnable
{
    void ApplyStun(float duration);
    bool IsStunned { get; }
}

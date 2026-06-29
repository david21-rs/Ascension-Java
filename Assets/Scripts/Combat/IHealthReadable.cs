// Interface exposing current and max health for UI bars.
public interface IHealthReadable
{
    float HealthPercent { get; }
    float CurrentHealth { get; }
    float MaxHealth { get; }
}

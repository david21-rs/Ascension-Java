// Run-scoped fragment balance with spend and change events.
using UnityEngine;
using UnityEngine.Events;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int balance;

    public UnityEvent<int> OnBalanceChanged;

    public int Balance => balance;

    void Awake()
    {
        if (OnBalanceChanged == null)
            OnBalanceChanged = new UnityEvent<int>();
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        balance += amount;
        OnBalanceChanged?.Invoke(balance);
    }

    public bool TrySpend(int amount)
    {
        if (amount > balance) return false;
        balance -= amount;
        OnBalanceChanged?.Invoke(balance);
        return true;
    }

    public void ResetWallet()
    {
        balance = 0;
        OnBalanceChanged?.Invoke(balance);
    }
}

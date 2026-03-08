using System;

namespace HostileTakeover.Runtime
{
    public sealed class CapitalWallet
    {
        public event Action<int> CapitalChanged;

        public int CurrentCapital { get; private set; }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            CurrentCapital += amount;
            CapitalChanged?.Invoke(CurrentCapital);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || amount > CurrentCapital)
            {
                return false;
            }

            CurrentCapital -= amount;
            CapitalChanged?.Invoke(CurrentCapital);
            return true;
        }
    }
}

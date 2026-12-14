using System;
using UnityEngine;

namespace AF
{
    public sealed class GoldWallet : MonoBehaviour
    {
        public event Action<int> Changed;

        public int Gold
        {
            get;
            private set;
        }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Gold += amount;
            Changed?.Invoke(Gold);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            if (Gold < amount)
            {
                return false;
            }

            Gold -= amount;
            Changed?.Invoke(Gold);
            return true;
        }
    }
}

using System;
using UnityEngine;

namespace AF
{
    public sealed class LevelModule : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] GoldWallet goldWallet;

        [Header("Stats")]
        [SerializeField, Min(1)] int level = 1;
        [SerializeField, Min(1)] int vitality = 1;

        [Header("Level Cost")]
        [SerializeField, Min(1)] int startingCost = 100;
        [SerializeField, Min(0)] int costIncreasePerLevel = 50;

        public event Action Changed;

        public int Level
        {
            get
            {
                return level;
            }
        }

        public int Vitality
        {
            get
            {
                return vitality;
            }
        }

        public int LevelUpCost
        {
            get
            {
                return startingCost + (level - 1) * costIncreasePerLevel;
            }
        }

        public bool TryLevelUpVitality()
        {
            if (!goldWallet.TrySpend(LevelUpCost))
            {
                return false;
            }

            vitality++;
            level++;

            Changed?.Invoke();
            return true;
        }
    }
}

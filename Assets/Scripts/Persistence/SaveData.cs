using System;
using System.Collections.Generic;
using UnityEngine;

namespace AF
{
    /*
    SaveData
        ├── scenePath: cena onde o jogador gravou
        └── scenes
            └── cena do castelo
                └── entidade: ID da armadura
                    └── componente: "drop-spawner"
                        └── estado: { "dropsSpawned": 3 }
    */

    [System.Serializable]
    public sealed class SaveData
    {
        public string scenePath;
        public List<SceneSaveData> scenes = new();
        public List<SavedItem> inventory = new();
        public string equippedWeaponId;
        public string[] favoriteIds;
    }

    [Serializable]
    public sealed class SceneSaveData
    {
        public string scenePath;
        public List<EntitySaveData> entities = new();
        public List<SavedDrop> drops = new();
    }

    [Serializable]
    public sealed class EntitySaveData
    {
        public string entityId;
        public List<ComponentSaveData> components = new();
    }

    [Serializable]
    public sealed class ComponentSaveData
    {
        public string key;
        public string state;
    }

    [Serializable]
    public sealed class SavedItem
    {
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public sealed class SavedDrop
    {
        public string itemId;
        public int quantity;
        public Vector3 position;
        public Quaternion rotation;
    }
}
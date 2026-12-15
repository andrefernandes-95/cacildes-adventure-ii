using System;
using System.Collections.Generic;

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
    }

    [Serializable]
    public sealed class SceneSaveData
    {
        public string scenePath;
        public List<EntitySaveData> entities = new();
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
}
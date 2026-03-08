using UnityEngine;

namespace HostileTakeover.Definitions
{
    public static class GameplayDefinitionDefaults
    {
        public static GameplayDefinitions CreateRuntimeDefaults()
        {
            var definitions = ScriptableObject.CreateInstance<GameplayDefinitions>();
            definitions.name = "Runtime GameplayDefinitions";
            definitions.ApplyDefaults(
                CreateArena(),
                CreatePlayer(),
                CreateEnemy(),
                CreateSpawner(),
                CreateStarterWeapon(),
                CreateCapital());
            definitions.Sanitize();
            return definitions;
        }

        public static ArenaDefinition CreateArena()
        {
            return CreateDefinition<ArenaDefinition>("Runtime ArenaDefinition");
        }

        public static PlayerDefinition CreatePlayer()
        {
            return CreateDefinition<PlayerDefinition>("Runtime PlayerDefinition");
        }

        public static EnemyDefinition CreateEnemy()
        {
            return CreateDefinition<EnemyDefinition>("Runtime EnemyDefinition");
        }

        public static SpawnerDefinition CreateSpawner()
        {
            return CreateDefinition<SpawnerDefinition>("Runtime SpawnerDefinition");
        }

        public static WeaponDefinition CreateStarterWeapon()
        {
            return CreateDefinition<WeaponDefinition>("Runtime WeaponDefinition");
        }

        public static CapitalDefinition CreateCapital()
        {
            return CreateDefinition<CapitalDefinition>("Runtime CapitalDefinition");
        }

        private static T CreateDefinition<T>(string name) where T : ScriptableObject
        {
            var definition = ScriptableObject.CreateInstance<T>();
            definition.name = name;
            definition.hideFlags = HideFlags.DontSave;
            return definition;
        }
    }
}

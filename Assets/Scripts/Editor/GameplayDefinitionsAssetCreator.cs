#if UNITY_EDITOR
using HostileTakeover.Definitions;
using UnityEditor;
using UnityEngine;

namespace HostileTakeover.Editor
{
    public static class GameplayDefinitionsAssetCreator
    {
        private const string ResourcesFolderPath = "Assets/Resources";
        private const string DefinitionsAssetPath = ResourcesFolderPath + "/GameplayDefinitions.asset";

        [MenuItem("Hostile Takeover/Create Default Gameplay Definitions")]
        public static void CreateDefaultGameplayDefinitions()
        {
            EnsureResourcesFolder();

            var existingDefinitions = AssetDatabase.LoadAssetAtPath<GameplayDefinitions>(DefinitionsAssetPath);
            if (existingDefinitions != null)
            {
                Selection.activeObject = existingDefinitions;
                EditorUtility.FocusProjectWindow();
                Debug.Log("GameplayDefinitions.asset already exists. Selected the existing asset instead of overwriting it.");
                return;
            }

            var definitions = ScriptableObject.CreateInstance<GameplayDefinitions>();
            var arena = GameplayDefinitionDefaults.CreateArena();
            var player = GameplayDefinitionDefaults.CreatePlayer();
            var enemy = GameplayDefinitionDefaults.CreateEnemy();
            var spawner = GameplayDefinitionDefaults.CreateSpawner();
            var starterWeapon = GameplayDefinitionDefaults.CreateStarterWeapon();
            var capital = GameplayDefinitionDefaults.CreateCapital();

            arena.hideFlags = HideFlags.None;
            player.hideFlags = HideFlags.None;
            enemy.hideFlags = HideFlags.None;
            spawner.hideFlags = HideFlags.None;
            starterWeapon.hideFlags = HideFlags.None;
            capital.hideFlags = HideFlags.None;

            definitions.ApplyDefaults(arena, player, enemy, spawner, starterWeapon, capital);
            definitions.Sanitize();

            AssetDatabase.CreateAsset(definitions, DefinitionsAssetPath);
            AssetDatabase.AddObjectToAsset(arena, definitions);
            AssetDatabase.AddObjectToAsset(player, definitions);
            AssetDatabase.AddObjectToAsset(enemy, definitions);
            AssetDatabase.AddObjectToAsset(spawner, definitions);
            AssetDatabase.AddObjectToAsset(starterWeapon, definitions);
            AssetDatabase.AddObjectToAsset(capital, definitions);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = definitions;
            EditorUtility.FocusProjectWindow();
            Debug.Log("Created Assets/Resources/GameplayDefinitions.asset with default sub-assets.");
        }

        private static void EnsureResourcesFolder()
        {
            if (AssetDatabase.IsValidFolder(ResourcesFolderPath))
            {
                return;
            }

            AssetDatabase.CreateFolder("Assets", "Resources");
        }
    }
}
#endif

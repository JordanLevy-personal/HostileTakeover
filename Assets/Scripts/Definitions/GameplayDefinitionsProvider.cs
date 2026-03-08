using UnityEngine;

namespace HostileTakeover.Definitions
{
    public static class GameplayDefinitionsProvider
    {
        private const string ResourcePath = "GameplayDefinitions";

        public static GameplayDefinitions LoadOrCreateDefaults()
        {
            var definitions = Resources.Load<GameplayDefinitions>(ResourcePath);
            if (definitions == null)
            {
                Debug.LogWarning(
                    "No GameplayDefinitions asset was found in Assets/Resources/GameplayDefinitions.asset. " +
                    "Using in-memory ScriptableObject defaults for now.");
                definitions = GameplayDefinitionDefaults.CreateRuntimeDefaults();
            }

            definitions.Sanitize();
            return definitions;
        }
    }
}

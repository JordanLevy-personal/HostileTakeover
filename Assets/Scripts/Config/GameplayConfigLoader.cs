using System.IO;
using UnityEngine;

namespace HostileTakeover.Config
{
    public static class GameplayConfigLoader
    {
        private const string ConfigFileName = "gameplay-config.json";

        public static GameplayConfig LoadOrDefault()
        {
            var config = GameplayConfig.CreateDefault();
            var configPath = Path.Combine(Application.streamingAssetsPath, ConfigFileName);

            if (!File.Exists(configPath))
            {
                config.Sanitize();
                return config;
            }

            try
            {
                var json = File.ReadAllText(configPath);
                var loadedConfig = JsonUtility.FromJson<GameplayConfig>(json);
                if (loadedConfig != null)
                {
                    config = loadedConfig;
                }
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"Unable to read gameplay config at {configPath}. Using defaults instead.\n{exception}");
            }

            config.Sanitize();
            return config;
        }
    }
}

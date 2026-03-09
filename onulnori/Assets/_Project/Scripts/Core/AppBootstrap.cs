using OnulNori.Services;
using UnityEngine;

namespace OnulNori.Core
{
    public class AppBootstrap : MonoBehaviour
    {
        private static bool _initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BeforeFirstSceneLoad()
        {
            EnsureRuntime();
        }

        public static void EnsureRuntime()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            LocalSaveManager.Load();
            AudioManager.Ensure();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            EnsureRuntime();
        }
    }
}

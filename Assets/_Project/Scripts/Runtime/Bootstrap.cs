using UnityEngine;

namespace Game
{
    // Runs before the first scene on every launch, so no scene has to carry setup objects.
    static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            // Mobile ignores vSync on most devices; an explicit cap gives even frame pacing and less heat.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            var root = new GameObject(nameof(GameLifetimeScope));
            Object.DontDestroyOnLoad(root);
            root.AddComponent<GameLifetimeScope>();
        }
    }
}

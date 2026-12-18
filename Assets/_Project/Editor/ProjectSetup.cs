using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Editor
{
    // The URP asset, boot scene and player settings are generated through Unity's API instead of hand-written YAML.
    // Runs once on first open; commit the generated files afterwards.
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string SettingsDir = "Assets/_Project/Settings";
        const string BootScene = "Assets/_Project/Scenes/Boot.unity";

        public static bool IsApplied => GraphicsSettings.defaultRenderPipeline != null;

        static ProjectSetup()
        {
            if (Application.isBatchMode) return; // CI goes through BuildScript.Build
            EditorApplication.delayCall += () => { if (!IsApplied) Apply(); };
        }

        [MenuItem("Tools/Game/Apply Mobile Project Setup")]
        public static void Apply()
        {
            SetupRenderPipeline();
            SetupPlayer();
            SetupBootScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[ProjectSetup] Mobile setup applied. Commit ProjectSettings/ and Assets/_Project/.");
        }

        static void SetupRenderPipeline()
        {
            if (IsApplied) return;
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, $"{SettingsDir}/Mobile_Renderer.asset");

            var urp = UniversalRenderPipelineAsset.Create(renderer);
            urp.supportsHDR = false;  // half the color-buffer bandwidth on mobile GPUs
            urp.msaaSampleCount = 2;  // near-free on tile-based GPUs
            urp.shadowDistance = 30f;
            AssetDatabase.CreateAsset(urp, $"{SettingsDir}/Mobile_URP.asset");
            GraphicsSettings.defaultRenderPipeline = urp;
        }

        static void SetupPlayer()
        {
            // Only replace Unity's defaults, so re-running setup never overwrites a game's own ids.
            if (PlayerSettings.companyName == "DefaultCompany") PlayerSettings.companyName = "z9Studio";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gcIncremental = true; // spreads GC over frames: fewer hitches
            foreach (var target in new[] { NamedBuildTarget.Android, NamedBuildTarget.iOS })
            {
                PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
                if (PlayerSettings.GetApplicationIdentifier(target).StartsWith("com.DefaultCompany"))
                    PlayerSettings.SetApplicationIdentifier(target, "com.z9studio.game");
            }
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; // Play Store requires 64-bit

            // Not exposed as public API; same approach the Input System package uses. 1 = Input System only.
            var player = new SerializedObject(Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings"));
            var input = player.FindProperty("activeInputHandler");
            if (input != null && input.intValue != 1)
            {
                input.intValue = 1;
                player.ApplyModifiedProperties();
                Debug.LogWarning("[ProjectSetup] Switched to the Input System. Restart the editor.");
            }
        }

        static void SetupBootScene()
        {
            if (!File.Exists(BootScene))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Additive);
                EditorSceneManager.SaveScene(scene, BootScene);
                EditorSceneManager.CloseScene(scene, true);
            }
            if (EditorBuildSettings.scenes.Length == 0)
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootScene, true) };
        }
    }
}

using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Game.Editor
{
    // CI entry point: game-ci/unity-builder `buildMethod: Game.Editor.BuildScript.Build`.
    public static class BuildScript
    {
        public static void Build()
        {
            if (!ProjectSetup.IsApplied) ProjectSetup.Apply();

            var target = EditorUserBuildSettings.activeBuildTarget;
            var path = Arg("-customBuildPath") ?? $"Builds/{target}/Game";

            // game-ci passes these from its `versioning` / `androidExportType` inputs.
            // "none" / 0 mean versioning is off: keep what Player Settings has.
            if (Arg("-buildVersion") is { } version && version != "none")
            {
                PlayerSettings.bundleVersion = version;
                PlayerSettings.iOS.buildNumber = version; // TestFlight rejects a repeated build number
            }
            if (int.TryParse(Arg("-androidVersionCode"), out var code) && code > 0)
                PlayerSettings.Android.bundleVersionCode = code;
            EditorUserBuildSettings.buildAppBundle = path.EndsWith(".aab");

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = path,
                target = target,
                options = BuildOptions.None,
            });
            if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
    }
}

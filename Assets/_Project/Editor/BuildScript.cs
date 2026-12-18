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
            if (Arg("-buildVersion") is { } version) PlayerSettings.bundleVersion = version;
            if (int.TryParse(Arg("-androidVersionCode"), out var code)) PlayerSettings.Android.bundleVersionCode = code;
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

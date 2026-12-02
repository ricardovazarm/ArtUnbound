using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ArtUnbound.EditorTools
{
    /// <summary>
    /// Build de Android desde linea de comandos (batchmode), para cuando el editor no
    /// esta disponible. Uso:
    ///   unity build . --target Android --execute-method ArtUnbound.EditorTools.CommandLineBuild.BuildAndroid -o ruta.apk
    /// Usa las escenas habilitadas en Build Settings y la configuracion del proyecto tal cual.
    /// </summary>
    public static class CommandLineBuild
    {
        private const string DefaultOutput = "ArtUnbound_v1.apk";

        public static void BuildAndroid()
        {
            string output = GetArg("-buildOutput") ?? DefaultOutput;
            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("[CommandLineBuild] No hay escenas habilitadas en Build Settings.");
                EditorApplication.Exit(2);
                return;
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log($"[CommandLineBuild] Result: {summary.result}, errors: {summary.totalErrors}, " +
                      $"size: {summary.totalSize}, output: {summary.outputPath}");

            if (summary.result != BuildResult.Succeeded)
                EditorApplication.Exit(1);
        }

        private static string GetArg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name) return args[i + 1];
            }
            return null;
        }
    }
}

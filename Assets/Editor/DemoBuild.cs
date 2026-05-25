#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class DemoBuild
{
    private const string MainScene = "Assets/ConfigAPI.unity";

    [MenuItem("BTA/Build/Build Windows Demo EXE")]
    public static void BuildWindowsDemo()
    {
        BuildDemo(
            BuildTarget.StandaloneWindows64,
            "Builds/Windows/BTA_Demo.exe"
        );
    }

    [MenuItem("BTA/Build/Build Linux Demo")]
    public static void BuildLinuxDemo()
    {
        BuildDemo(
            BuildTarget.StandaloneLinux64,
            "Builds/Linux/BTA_Demo.x86_64"
        );
    }

    private static void BuildDemo(BuildTarget target, string outputPath)
    {
        if (!File.Exists(MainScene))
        {
            Debug.LogError($"Cena principal não encontrada: {MainScene}");
            return;
        }

        string directory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { MainScene },
            locationPathName = outputPath,
            target = target,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"Build concluído: {outputPath} ({summary.totalSize} bytes)");
        }
        else
        {
            Debug.LogError($"Build falhou: {summary.result}. Verifique se o módulo da plataforma está instalado no Unity Hub.");
        }
    }
}
#endif

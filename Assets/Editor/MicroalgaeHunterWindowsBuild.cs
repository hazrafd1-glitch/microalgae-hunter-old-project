using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Creates a standalone Windows x64 build from the enabled MainMenu and Sarawak field scenes.
/// Requires the project to have passed its Play Mode smoke tests first.
/// </summary>
public static class MicroalgaeHunterWindowsBuild
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string FieldScenePath = "Assets/Scenes/Sarawak/SarawakFieldScene.unity";
    private const string DefaultOutputFolder = "Builds/Windows";
    private const string ExecutableName = "MicroalgaeHunter.exe";

    [MenuItem("Microalgae Hunter/Build/Build Windows x64 Release", false, 2)]
    public static void BuildWindowsRelease()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
        {
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
            EditorUtility.DisplayDialog("Windows x64 Build Target",
                switched
                    ? "Unity has switched to Windows 64-bit. Let the Editor finish reimporting, then run Build Windows x64 Release again."
                    : "Unity could not switch to Windows 64-bit. Install Windows Build Support (IL2CPP or Mono) in Unity Hub, then try again.",
                "OK");
            return;
        }

        EditorBuildSettingsScene[] enabledScenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled).ToArray();
        int menuIndex = Array.FindIndex(enabledScenes, scene => scene.path == MenuScenePath);
        int fieldIndex = Array.FindIndex(enabledScenes, scene => scene.path == FieldScenePath);

        if (menuIndex != 0 || fieldIndex != 1)
        {
            EditorUtility.DisplayDialog("Build Settings Need Attention",
                "Enable MainMenu as scene 0 and SarawakFieldScene as scene 1 in Build Settings. Keep other project scenes if needed, after these two startup scenes.",
                "OK");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath) == null ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>(FieldScenePath) == null)
        {
            EditorUtility.DisplayDialog("Build Stopped",
                "MainMenu or SarawakFieldScene asset is missing. Run Build Complete Playable Demo first.",
                "OK");
            return;
        }

        string outputFolder = Path.GetFullPath(DefaultOutputFolder);
        string executablePath = Path.Combine(outputFolder, ExecutableName);
        if (File.Exists(executablePath) &&
            !EditorUtility.DisplayDialog("Replace Existing Build?",
                "An existing MicroalgaeHunter.exe was found in Builds/Windows. Replace this build?",
                "Replace Build", "Cancel"))
            return;

        if (!EditorUtility.DisplayDialog("Build Microalgae Hunter — Windows x64",
            "This creates a standalone Windows 64-bit player in Builds/Windows. Only proceed after completing the Play Mode smoke test. The output folder will contain the EXE, its required data folder and a player README.",
            "Build Windows", "Cancel"))
            return;

        Directory.CreateDirectory(outputFolder);
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = enabledScenes.Select(scene => scene.path).ToArray(),
            locationPathName = executablePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        try
        {
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            StringBuilder result = new StringBuilder();
            result.AppendLine("MICROALGAE HUNTER — WINDOWS x64 BUILD");
            result.AppendLine("Result: " + summary.result);
            result.AppendLine("Unity version: " + Application.unityVersion);
            result.AppendLine("Version: " + PlayerSettings.bundleVersion);
            result.AppendLine("Scenes: " + enabledScenes.Length);
            result.AppendLine("Size: " + (summary.totalSize / (1024f * 1024f)).ToString("F1") + " MB");
            result.AppendLine("Warnings: " + summary.totalWarnings);
            result.AppendLine("Errors: " + summary.totalErrors);
            result.AppendLine("Output: " + executablePath);
            Debug.Log(result.ToString());

            if (summary.result != BuildResult.Succeeded)
            {
                EditorUtility.DisplayDialog("Windows Build Not Successful",
                    "Build result: " + summary.result + "\nErrors: " + summary.totalErrors +
                    "\nSee the Unity Console for the report. No playable release is claimed.",
                    "OK");
                return;
            }

            File.WriteAllText(Path.Combine(outputFolder, "README.txt"), CreateReadme());
            EditorUtility.DisplayDialog("Windows Build Created",
                "Build completed successfully. Test MicroalgaeHunter.exe from Builds/Windows on a Windows PC without the Unity Editor before sharing it.",
                "OK");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorUtility.DisplayDialog("Windows Build Failed",
                "Unity reported an exception. Check the Console and install the required Windows Build Support module in Unity Hub if needed.",
                "OK");
        }
    }

    private static string CreateReadme()
    {
        return
            "MICROALGAE HUNTER — WINDOWS PC BUILD\n" +
            "=====================================\n\n" +
            "HOW TO START\n" +
            "Run MicroalgaeHunter.exe. Choose ENTER FIELD from the main menu.\n\n" +
            "CONTROLS\n" +
            "WASD: move | Mouse: look | Space: jump | Shift: sprint | E: interact with the aimed target\n" +
            "1-4: select research tools | Q: cycle tools | J: Field Journal | K: Species Codex\n" +
            "F1: objective checklist | R: recover to safe ground | Esc: pause\n" +
            "G: board / exit the 4x4 or river skiff | M: world map | T: weather | V: observe wildlife\n" +
            "At Coordinator Nara: E talk | 7 accept optional wildlife survey | 8 accept sample contract | C claim rewards\n" +
            "4x4: W/S drive, A/D steer, Space brake | River skiff: W/S move, A/D steer\n\n" +
            "RESEARCH TOOLS\n" +
            "Water bottle and plankton net collect samples. The bio-scanner records observations\n" +
            "and can briefly disrupt BLACKWATER security non-lethally. The water-quality meter\n" +
            "records illustrative in-game readings; it does not collect specimens.\n\n" +
            "IMPORTANT\n" +
            "BLACKWATER and its storyline are fictional. In-game readings are simulated and\n" +
            "must not be used as real environmental measurements or scientific evidence.\n" +
            "Wildlife observation is optional. Human threats are captured, drones disabled,\n" +
            "and researchers rescued; killing is not required.\n\n" +
            "Keep the EXE and its accompanying _Data folder together. This is a PC-first\n" +
            "educational prototype. Check the project release notes for known limitations.\n";
    }
}

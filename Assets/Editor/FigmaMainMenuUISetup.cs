using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class FigmaMainMenuUISetup
{
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private const string TmpPackageSettingsPath = "Packages/com.unity.ugui/Runtime/TMP/TMP_Settings.cs";
    private const string TmpImportAttemptKey = "FigmaMainMenuUISetup.TmpEssentialsImportAttempted";

    [InitializeOnLoadMethod]
    private static void EnsureTmpEssentials()
    {
        EditorApplication.delayCall += ImportTmpEssentialsIfMissing;
    }

    private static void ImportTmpEssentialsIfMissing()
    {
        if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath) != null ||
            SessionState.GetBool(TmpImportAttemptKey, false))
            return;

        SessionState.SetBool(TmpImportAttemptKey, true);
        UnityEditor.PackageManager.PackageInfo package =
            UnityEditor.PackageManager.PackageInfo.FindForAssetPath(TmpPackageSettingsPath);
        if (package == null)
        {
            Debug.LogError("FigmaMainMenuUISetup: Could not locate the uGUI package to import TextMesh Pro essentials.");
            return;
        }

        string packagePath = Path.Combine(package.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
        if (!File.Exists(packagePath))
        {
            Debug.LogError("FigmaMainMenuUISetup: TMP Essential Resources.unitypackage was not found in the uGUI package.");
            return;
        }

        AssetDatabase.ImportPackage(packagePath, false);
    }

    [MenuItem("Tools/Roomba Rampage/Install Figma Main Menu")]
    private static void Install()
    {
        MenuManager manager = Object.FindAnyObjectByType<MenuManager>();
        if (manager == null)
        {
            Debug.LogError("FigmaMainMenuUISetup: Open the MainMenu scene before installing the UI.");
            return;
        }

        Canvas canvas = manager.GetComponent<Canvas>();
        if (canvas == null)
            canvas = manager.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("FigmaMainMenuUISetup: MenuManager must be attached to a Canvas.");
            return;
        }

        if (canvas.GetComponent<FigmaMainMenuUI>() == null)
            Undo.AddComponent<FigmaMainMenuUI>(canvas.gameObject);

        EditorUtility.SetDirty(canvas.gameObject);
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Selection.activeGameObject = canvas.gameObject;
        Debug.Log("FigmaMainMenuUISetup: The runtime UI will be built when the MainMenu scene starts.");
    }

    [MenuItem("Tools/Roomba Rampage/Install Figma Main Menu", true)]
    private static bool CanInstall()
    {
        return Object.FindAnyObjectByType<MenuManager>() != null;
    }
}

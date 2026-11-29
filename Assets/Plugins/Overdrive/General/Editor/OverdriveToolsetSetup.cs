using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

/// <summary>
/// Standalone setup utility for installing the Overdrive Toolset Manager and its dependencies.
/// Expects one Shared and one Manager tarball beside this script, with optional
/// version suffixes in their filenames. No internet connection required.
/// </summary>
public static class OverdriveToolsetSetup
{
    private const string SHARED_PACKAGE = "com.overdrive.shared";
    private const string MANAGER_PACKAGE = "com.overdrive.toolset-manager";
    private const string PENDING_DIALOG_KEY = "Overdrive_Setup_PendingCompleteDialog";
    private const string MANAGER_WINDOW_TYPE = "Overdrive.ToolsetManager.OverdriveToolsetManager, Overdrive.ToolsetManager.Editor";

    private class SetupPostprocessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            foreach (string path in importedAssets)
            {
                if (path.EndsWith("OverdriveToolsetSetup.cs", System.StringComparison.OrdinalIgnoreCase))
                {
                    EditorApplication.delayCall += AutoInstallOnImport;
                    break;
                }
            }
        }

        private static void AutoInstallOnImport()
        {
            ListInstalledPackages(installed =>
            {
                if (!installed.ContainsKey(MANAGER_PACKAGE))
                {
                    Debug.Log("[Overdrive Setup] Installer imported. Starting automatic installation...");
                    InstallToolsetManagerInternal(isAuto: true);
                }
            },
            onError: null);
        }
    }

    [InitializeOnLoadMethod]
    private static void RegisterReloadCleanup()
    {
        AssemblyReloadEvents.beforeAssemblyReload += EditorUtility.ClearProgressBar;
        EditorApplication.quitting += EditorUtility.ClearProgressBar;

        EditorApplication.delayCall += CheckSetupCompleteAcrossReload;
    }

    private static void CheckSetupCompleteAcrossReload()
    {
        EditorUtility.ClearProgressBar();
        if (SessionState.GetBool(PENDING_DIALOG_KEY, false))
        {
            ShowCompletionWhenManagerReady();
        }
    }

    private static bool waitingForManager;

    // UPM reports success before the new package compiles and the domain reloads,
    // so wait until the Manager window type (and its menu item) is actually loaded.
    private static void ShowCompletionWhenManagerReady()
    {
        if (waitingForManager)
            return;

        waitingForManager = true;
        EditorApplication.update += Poll;

        void Poll()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            if (System.Type.GetType(MANAGER_WINDOW_TYPE) == null)
                return;

            EditorApplication.update -= Poll;
            waitingForManager = false;

            if (!SessionState.GetBool(PENDING_DIALOG_KEY, false))
                return;

            SessionState.EraseBool(PENDING_DIALOG_KEY);
            Debug.Log("[Overdrive Setup] Overdrive Toolset Manager installed. Open it via Window > Overdrive > Toolset Manager.");
            ShowCompletionDialog();
        }
    }

    private static void ShowCompletionDialog()
    {
        bool openNow = EditorUtility.DisplayDialog(
            "Overdrive Setup Complete",
            "Overdrive Toolset Manager has been installed successfully!\n\nWould you like to open the Toolset Manager now?",
            "Open Toolset Manager",
            "Later"
        );

        if (openNow)
        {
            OpenManagerWindow();
        }
    }

    private static void OpenManagerWindow()
    {
        EditorApplication.delayCall += () =>
        {
            EditorApplication.ExecuteMenuItem("Window/Overdrive/Toolset Manager");
        };
    }

    [MenuItem("Tools/Overdrive/Install Toolset Manager Package", false, 100)]
    public static void InstallToolsetManager()
    {
        InstallToolsetManagerInternal(isAuto: false);
    }

    [MenuItem("Tools/Overdrive/Install Toolset Manager Package", true)]
    public static bool InstallToolsetManager_Validate()
    {
        return !IsManagerInstalledInManifest();
    }

    private static bool IsManagerInstalledInManifest()
    {
        try
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string manifestPath = Path.Combine(projectRoot, "Packages", "manifest.json");
            if (File.Exists(manifestPath))
            {
                string json = File.ReadAllText(manifestPath);
                return json.Contains($"\"{MANAGER_PACKAGE}\"");
            }
        }
        catch
        {
            // If unable to read manifest, leave menu item enabled as fallback
        }
        return false;
    }

    private static void InstallToolsetManagerInternal(bool isAuto)
    {
        EditorUtility.ClearProgressBar();

        string setupDir = FindSetupDirectory();
        if (setupDir == null)
        {
            Debug.LogError("[Overdrive Setup] Could not locate the setup script directory.");
            return;
        }

        if (!TryFindTarball(setupDir, SHARED_PACKAGE, out string sharedTgz))
            return;
        if (!TryFindTarball(setupDir, MANAGER_PACKAGE, out string managerTgz))
            return;

        Debug.Log("[Overdrive Setup] Checking installed packages...");

        ListInstalledPackages(installed =>
        {
            // Step 1: Install Shared if not already present
            if (installed.ContainsKey(SHARED_PACKAGE))
            {
                Debug.Log($"[Overdrive Setup] Shared Framework already installed, skipping.");
                EnsureManager(installed, managerTgz, isAuto);
            }
            else
            {
                Debug.Log("[Overdrive Setup] Installing Overdrive Shared Framework...");
                InstallFromFile(sharedTgz,
                    onSuccess: () =>
                    {
                        Debug.Log("[Overdrive Setup] Overdrive Shared Framework installed.");
                        EnsureManager(installed, managerTgz, isAuto);
                    },
                    onError: err =>
                    {
                        Debug.LogError($"[Overdrive Setup] Failed to install Shared Framework: {err}");
                    }
                );
            }
        },
        onError: err =>
        {
            Debug.LogError($"[Overdrive Setup] Failed to list installed packages: {err}");
        });
    }

    private static void EnsureManager(Dictionary<string, string> installed, string managerTgz, bool isAuto)
    {
        // Step 2: Install Manager only if not already present
        if (installed.ContainsKey(MANAGER_PACKAGE))
        {
            if (!isAuto)
            {
                EditorUtility.DisplayDialog(
                    "Already Installed",
                    "Overdrive Toolset Manager is already installed.\n\nUse Window > Overdrive > Toolset Manager to manage your packages.",
                    "OK"
                );
            }
            return;
        }

        Debug.Log("[Overdrive Setup] Installing Overdrive Toolset Manager...");
        SessionState.SetBool(PENDING_DIALOG_KEY, true);

        InstallFromFile(managerTgz,
            onSuccess: ShowCompletionWhenManagerReady,
            onError: err =>
            {
                SessionState.EraseBool(PENDING_DIALOG_KEY);
                Debug.LogError($"[Overdrive Setup] Failed to install Toolset Manager: {err}");
            }
        );
    }

    // --- Internal helpers ---

    private static bool TryFindTarball(string setupDir, string packageName, out string tarballPath)
    {
        tarballPath = null;
        var candidates = new List<string>();
        foreach (string path in Directory.GetFiles(setupDir, "*.tgz", SearchOption.TopDirectoryOnly))
        {
            string filename = Path.GetFileName(path);
            if (filename == packageName + ".tgz" ||
                filename.StartsWith(packageName + "-", System.StringComparison.Ordinal))
            {
                candidates.Add(path);
            }
        }

        if (candidates.Count == 0)
        {
            Debug.LogError($"[Overdrive Setup] Missing tarball for {packageName} in {setupDir}. Expected {packageName}.tgz or {packageName}-<version>.tgz.");
            return false;
        }

        if (candidates.Count > 1)
        {
            Debug.LogError($"[Overdrive Setup] Multiple tarballs for {packageName}: {string.Join(", ", candidates)}. Keep exactly one bundled tarball per package.");
            return false;
        }

        tarballPath = Path.GetFullPath(candidates[0]);
        return true;
    }

    private static string FindSetupDirectory()
    {
        string[] guids = AssetDatabase.FindAssets("OverdriveToolsetSetup t:Script");
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (assetPath.Contains("OverdriveToolsetSetup"))
            {
                // Convert asset-relative path to absolute filesystem path
                string dir = Path.GetDirectoryName(assetPath);
                return Path.GetFullPath(Path.Combine(Application.dataPath, "..", dir));
            }
        }
        return null;
    }

    private static void ListInstalledPackages(System.Action<Dictionary<string, string>> onSuccess, System.Action<string> onError)
    {
        var listReq = Client.List(true, false);

        EditorApplication.update += Poll;

        void Poll()
        {
            if (!listReq.IsCompleted) return;

            EditorApplication.update -= Poll;

            if (listReq.Status == StatusCode.Success)
            {
                var result = new Dictionary<string, string>();
                foreach (var p in listReq.Result)
                    result[p.name] = p.version;
                onSuccess(result);
            }
            else
            {
                onError(listReq.Error?.message ?? "Failed to list packages");
            }
        }
    }

    private static void InstallFromFile(string absoluteTgzPath, System.Action onSuccess, System.Action<string> onError)
    {
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string cachedTgzPath = Path.Combine(projectRoot, "OverdrivePackageCache", Path.GetFileName(absoluteTgzPath));
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(cachedTgzPath));
            File.Copy(absoluteTgzPath, cachedTgzPath, true);
        }
        catch (IOException ex)
        {
            onError($"Could not cache bundled tarball: {ex.Message}");
            return;
        }
        catch (System.UnauthorizedAccessException ex)
        {
            onError($"Could not access package cache: {ex.Message}");
            return;
        }

        // UPM resolves relative file URIs from the project's Packages directory.
        string relativePath = Path.GetRelativePath(Path.Combine(projectRoot, "Packages"), cachedTgzPath).Replace("\\", "/");
        string fileUri = "file:./" + relativePath;
        var addReq = Client.Add(fileUri);

        EditorApplication.update += Poll;

        void Poll()
        {
            if (!addReq.IsCompleted) return;

            EditorApplication.update -= Poll;

            if (addReq.Status == StatusCode.Success)
                onSuccess();
            else
                onError(addReq.Error?.message ?? "Package install failed");
        }
    }
}

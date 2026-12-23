using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class CodexEditorConnection
{
    private static readonly string ConnectionDirectory =
        Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Temp", "CodexEditorConnection"));
    private static readonly int EditorProcessId = ReadProcessId();
    private static double nextCheck;
    private static FileSystemWatcher watcher;
    private static long lastChange;
    private static int refreshCount;
    private const string RefreshCountKey = "CodexEditorConnection.RefreshCount";

    static CodexEditorConnection()
    {
        if (Application.isBatchMode || AssetDatabase.IsAssetImportWorkerProcess())
            return;

        refreshCount = SessionState.GetInt(RefreshCountKey, 0);
        EditorApplication.update += RespondToRequest;
        EditorApplication.update += RefreshWhenIdle;
        AssemblyReloadEvents.beforeAssemblyReload += StopWatching;
        EditorApplication.quitting += StopWatching;
        watcher = new FileSystemWatcher(Path.Combine(Application.dataPath, "_Project"))
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite
        };
        watcher.Created += OnChange;
        watcher.Changed += OnChange;
        watcher.Deleted += OnChange;
        watcher.Renamed += OnChange;
        watcher.Error += (_, __) => QueueRefresh();
        watcher.EnableRaisingEvents = true;
    }

    private static void StopWatching()
    {
        watcher?.Dispose();
        watcher = null;
    }

    // FileSystemWatcher callbacks run on worker threads. Only the Editor update may call Unity.
    private static void OnChange(object sender, FileSystemEventArgs e)
    {
        if (e.Name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) ||
            e.Name.EndsWith("~", StringComparison.Ordinal)) return;
        QueueRefresh();
    }

    private static void QueueRefresh() =>
        Interlocked.Exchange(ref lastChange, Stopwatch.GetTimestamp());

    private static void RefreshWhenIdle()
    {
        long stamp = Interlocked.Read(ref lastChange);
        if (stamp == 0 || Stopwatch.GetTimestamp() - stamp < 2 * Stopwatch.Frequency ||
            EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer) return;
        if (Interlocked.CompareExchange(ref lastChange, 0, stamp) != stamp) return;

        SessionState.SetInt(RefreshCountKey, ++refreshCount);
        AssetDatabase.Refresh();
    }

    private static int ReadProcessId()
    {
        using var process = Process.GetCurrentProcess();
        return process.Id;
    }

    private static void RespondToRequest()
    {
        if (EditorApplication.timeSinceStartup < nextCheck)
            return;

        nextCheck = EditorApplication.timeSinceStartup + 1;
        string requestPath = Path.Combine(ConnectionDirectory, "request.txt");
        if (!File.Exists(requestPath))
            return;

        try
        {
            string request = File.ReadAllText(requestPath).Trim();
            if (!Guid.TryParseExact(request, "N", out Guid requestId))
                return;

            string responsePath = Path.Combine(ConnectionDirectory, $"{requestId:N}.json");
            if (File.Exists(responsePath))
                return;

            Scene activeScene = SceneManager.GetActiveScene();
            var snapshot = new Snapshot
            {
                editorProcessId = EditorProcessId,
                unityVersion = Application.unityVersion,
                projectPath = Path.GetDirectoryName(Application.dataPath),
                activeScene = activeScene.name,
                activeScenePath = activeScene.path,
                isPlaying = EditorApplication.isPlaying,
                watching = watcher != null && watcher.EnableRaisingEvents,
                refreshCount = refreshCount,
                rootObjects = activeScene.isLoaded
                    ? activeScene.GetRootGameObjects().Select(root => root.name).ToArray()
                    : Array.Empty<string>()
            };

            string temporaryPath = responsePath + ".tmp";
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(snapshot));
            File.Move(temporaryPath, responsePath);
        }
        catch (IOException)
        {
            // The Editor can retry if the client is updating or removing the request.
        }
        catch (UnauthorizedAccessException)
        {
            // A later request may become available after the directory is unlocked.
        }
    }

    [Serializable]
    private sealed class Snapshot
    {
        public int editorProcessId;
        public string unityVersion;
        public string projectPath;
        public string activeScene;
        public string activeScenePath;
        public bool isPlaying;
        public bool watching;
        public int refreshCount;
        public string[] rootObjects;
    }
}

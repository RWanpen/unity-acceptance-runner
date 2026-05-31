using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UnityAcceptanceRunner.Editor
{
    [InitializeOnLoad]
    public static class EditorCommandBridge
    {
        private const double PollIntervalSeconds = 1.0;
        private static readonly string BridgeDirectory = Path.Combine("Library", "AcceptanceRunner");
        private static readonly string CommandPath = Path.Combine(BridgeDirectory, "command.txt");
        private static readonly string StatusPath = Path.Combine(BridgeDirectory, "status.txt");
        private static readonly string LastResultPath = Path.Combine(BridgeDirectory, "last-result.txt");

        private static double _nextPollTime;
        private static bool _isRunning;

        static EditorCommandBridge()
        {
            Start();
        }

        [MenuItem("Tools/Acceptance Runner/Start Command Bridge", false, 10)]
        public static void Start()
        {
            Directory.CreateDirectory(BridgeDirectory);
            EditorApplication.update -= Poll;
            EditorApplication.update += Poll;
            WriteStatus("listening");
        }

        [MenuItem("Tools/Acceptance Runner/Stop Command Bridge", false, 11)]
        public static void Stop()
        {
            EditorApplication.update -= Poll;
            WriteStatus("stopped");
        }

        [MenuItem("Tools/Acceptance Runner/Show Bridge Paths", false, 12)]
        public static void ShowPaths()
        {
            Debug.Log("[EditorCommandBridge] command: " + Path.GetFullPath(CommandPath));
            Debug.Log("[EditorCommandBridge] status: " + Path.GetFullPath(StatusPath));
            Debug.Log("[EditorCommandBridge] last result: " + Path.GetFullPath(LastResultPath));
        }

        private static void Poll()
        {
            if (_isRunning || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }

            if (EditorApplication.timeSinceStartup < _nextPollTime)
            {
                return;
            }

            _nextPollTime = EditorApplication.timeSinceStartup + PollIntervalSeconds;
            if (!File.Exists(CommandPath))
            {
                return;
            }

            var rawCommand = File.ReadAllText(CommandPath).Trim();
            if (string.IsNullOrWhiteSpace(rawCommand))
            {
                File.Delete(CommandPath);
                return;
            }

            _isRunning = true;
            try
            {
                File.Delete(CommandPath);
                WriteStatus("running " + rawCommand);
                if (!EditorCommandRegistry.TryExecute(rawCommand, out var error))
                {
                    throw new InvalidOperationException(error);
                }

                WriteResult("OK", rawCommand, null);
                WriteStatus("idle");
            }
            catch (Exception ex)
            {
                Debug.LogError("[EditorCommandBridge] Command failed: " + rawCommand + "\n" + ex);
                WriteResult("ERROR", rawCommand, ex.ToString());
                WriteStatus("error");
            }
            finally
            {
                _isRunning = false;
            }
        }

        private static void WriteStatus(string status)
        {
            Directory.CreateDirectory(BridgeDirectory);
            File.WriteAllText(StatusPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {status}");
        }

        private static void WriteResult(string state, string command, string detail)
        {
            Directory.CreateDirectory(BridgeDirectory);
            File.WriteAllText(
                LastResultPath,
                $"time={DateTime.Now:yyyy-MM-dd HH:mm:ss}\nstate={state}\ncommand={command}\n{detail ?? string.Empty}");
        }
    }
}

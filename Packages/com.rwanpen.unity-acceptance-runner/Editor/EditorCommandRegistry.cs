using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityAcceptanceRunner.Editor
{
    public static class EditorCommandRegistry
    {
        private static readonly Dictionary<string, Action> Commands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);

        public static IReadOnlyList<string> CommandNames => Commands.Keys.OrderBy(item => item).ToArray();

        public static void Register(string commandName, Action action)
        {
            if (string.IsNullOrWhiteSpace(commandName))
            {
                throw new ArgumentException("Command name is required.", nameof(commandName));
            }

            Commands[commandName.Trim()] = action ?? throw new ArgumentNullException(nameof(action));
        }

        public static bool TryExecute(string commandName, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(commandName))
            {
                error = "Command name is empty.";
                return false;
            }

            if (!Commands.TryGetValue(commandName.Trim(), out var action))
            {
                error = "Unknown command: " + commandName;
                return false;
            }

            action();
            return true;
        }
    }
}

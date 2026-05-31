using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace UnityAcceptanceRunner.Editor
{
    public static class AcceptanceReport
    {
        public static void WriteMarkdown(string projectRelativePath, AcceptanceSuite suite)
        {
            if (suite == null)
            {
                throw new ArgumentNullException(nameof(suite));
            }

            var fullPath = ToProjectPath(projectRelativePath);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(fullPath, BuildMarkdown(suite), Encoding.UTF8);
        }

        public static string BuildMarkdown(AcceptanceSuite suite)
        {
            var builder = new StringBuilder();
            builder.AppendLine("# " + suite.Name);
            builder.AppendLine();
            builder.AppendLine($"> Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"> Result: {(suite.Passed ? "PASS" : "FAIL")}");
            builder.AppendLine();
            builder.AppendLine("## Summary");
            builder.AppendLine();
            builder.AppendLine("- Passed: " + suite.PassedCount);
            builder.AppendLine("- Failed: " + suite.FailedCount);
            builder.AppendLine("- Total: " + suite.Results.Count);
            builder.AppendLine();
            builder.AppendLine("## Checks");
            builder.AppendLine();

            foreach (var result in suite.Results)
            {
                builder.Append("- ");
                builder.Append(result.Passed ? "PASS" : "FAIL");
                builder.Append(' ');
                builder.Append(result.Name);
                if (!string.IsNullOrWhiteSpace(result.Detail))
                {
                    builder.Append(": ");
                    builder.Append(result.Detail);
                }
                builder.AppendLine();
            }

            return builder.ToString();
        }

        private static string ToProjectPath(string projectRelativePath)
        {
            if (string.IsNullOrWhiteSpace(projectRelativePath))
            {
                throw new ArgumentException("Report path is required.", nameof(projectRelativePath));
            }

            if (Path.IsPathRooted(projectRelativePath))
            {
                return projectRelativePath;
            }

            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", projectRelativePath));
        }
    }
}

# Unity Acceptance Runner

Unity Acceptance Runner is a small Unity Editor package for command-file driven editor automation and lightweight visual acceptance checks.

It is intended for local automation agents, CI scripts, and batchmode workflows that need to ask an already-open Unity Editor to run a known command, capture results, and write a simple report.

## Features

- File-based Unity Editor command bridge.
- Command registry with safe, explicit command names.
- Batchmode-friendly acceptance runner with process exit codes.
- Markdown report writer for PASS / FAIL evidence.
- Screenshot brightness and variance metrics for basic visual regression gates.
- A self-contained sample acceptance that uses temporary scene objects only.

## Installation

Add the package through Unity Package Manager with a local path:

```text
Packages/com.rwanpen.unity-acceptance-runner
```

Or copy `Packages/com.rwanpen.unity-acceptance-runner` into your project's `Packages/` directory.

## Command Bridge

The editor bridge polls:

```text
Library/AcceptanceRunner/command.txt
```

and writes:

```text
Library/AcceptanceRunner/status.txt
Library/AcceptanceRunner/last-result.txt
```

Example PowerShell command:

```powershell
Set-Content -Path "Library/AcceptanceRunner/command.txt" -Value "sample-acceptance"
Get-Content -Path "Library/AcceptanceRunner/last-result.txt"
```

Only registered commands can run. Unknown commands fail with an error in `last-result.txt`.

## Registering Commands

Create an editor script that registers a command after domain reload:

```csharp
using UnityEditor;
using UnityAcceptanceRunner.Editor;

[InitializeOnLoad]
public static class ProjectAcceptanceCommands
{
    static ProjectAcceptanceCommands()
    {
        EditorCommandRegistry.Register("my-acceptance", () =>
        {
            var suite = new AcceptanceSuite("My Acceptance");
            suite.Check("example condition", true, "details");
            AcceptanceReport.WriteMarkdown("AcceptanceReports/my-acceptance.md", suite);
            if (!suite.Passed && UnityEngine.Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
        });
    }
}
```

## Batchmode Example

You can run a command directly without the polling bridge:

```bash
Unity.exe -batchmode -quit -projectPath . -executeMethod UnityAcceptanceRunner.Editor.SampleAcceptance.RunFromBatchmode
```

## Visual Metrics

`ScreenshotMetricAnalyzer` calculates:

- `brightness`: average luminance in the sampled image.
- `variance`: luminance variance, useful for catching blank or nearly flat screenshots.

These metrics are intentionally simple. They are a guardrail against empty frames, black screens, or unreadable screenshots, not a replacement for product review.

## Repository Scope

This repository contains only generic Unity Editor automation code and a generated-object sample. It should not contain product art, game scenes, story text, proprietary configuration, local logs, or editor cache folders.

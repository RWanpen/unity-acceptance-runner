using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UnityAcceptanceRunner.Editor
{
    [InitializeOnLoad]
    public static class SampleAcceptance
    {
        private const string ReportPath = "AcceptanceReports/sample-acceptance.md";
        private const string ScreenshotPath = "AcceptanceReports/sample-acceptance.png";
        private const int RenderSize = 256;

        static SampleAcceptance()
        {
            EditorCommandRegistry.Register("sample-acceptance", RunFromMenu);
        }

        [MenuItem("Tools/Acceptance Runner/Run Sample Acceptance")]
        public static void RunFromMenu()
        {
            Run(exitOnComplete: false);
        }

        public static void RunFromBatchmode()
        {
            Run(exitOnComplete: true);
        }

        public static bool Run(bool exitOnComplete)
        {
            var suite = new AcceptanceSuite("Sample Acceptance");
            try
            {
                var metrics = RenderSampleAndAnalyze();
                suite.Check("sample render brightness threshold", metrics.Brightness > 0.20f, $"brightness={metrics.Brightness:0.000}");
                suite.Check("sample render variance threshold", metrics.Variance > 0.01f, $"variance={metrics.Variance:0.000}");
                suite.Check("sample count is non-zero", metrics.SampledPixels > 0, $"sampledPixels={metrics.SampledPixels}");
            }
            catch (Exception ex)
            {
                suite.Check("sample acceptance exception", false, ex.Message);
                Debug.LogException(ex);
            }

            AcceptanceReport.WriteMarkdown(ReportPath, suite);
            if (!suite.Passed)
            {
                Debug.LogError("[SampleAcceptance] failed. Report: " + ReportPath);
                if (exitOnComplete && Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
                return false;
            }

            Debug.Log("[SampleAcceptance] passed. Report: " + ReportPath);
            if (exitOnComplete && Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }

            return true;
        }

        private static ScreenshotMetrics RenderSampleAndAnalyze()
        {
            var root = new GameObject("AcceptanceRunnerSampleRoot");
            var cameraObject = new GameObject("AcceptanceRunnerSampleCamera");
            var lightObject = new GameObject("AcceptanceRunnerSampleLight");
            var renderTexture = new RenderTexture(RenderSize, RenderSize, 24, RenderTextureFormat.ARGB32);
            var texture = new Texture2D(RenderSize, RenderSize, TextureFormat.RGBA32, false);

            try
            {
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = "AcceptanceRunnerSampleCube";
                cube.transform.SetParent(root.transform, false);
                cube.transform.position = Vector3.zero;
                cube.transform.rotation = Quaternion.Euler(18f, 35f, 0f);

                var renderer = cube.GetComponent<Renderer>();
                if (renderer != null)
                {
                    var material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                    material.color = new Color(0.16f, 0.62f, 0.86f);
                    renderer.sharedMaterial = material;
                }

                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.2f;
                light.transform.rotation = Quaternion.Euler(45f, -25f, 0f);

                var camera = cameraObject.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.08f, 0.09f, 0.11f);
                camera.orthographic = true;
                camera.orthographicSize = 1.25f;
                camera.transform.position = new Vector3(0f, 0.35f, -4f);
                camera.transform.LookAt(Vector3.zero);
                camera.targetTexture = renderTexture;
                camera.Render();

                var previous = RenderTexture.active;
                RenderTexture.active = renderTexture;
                texture.ReadPixels(new Rect(0, 0, RenderSize, RenderSize), 0, 0);
                texture.Apply();
                RenderTexture.active = previous;

                var screenshotFullPath = ToProjectPath(ScreenshotPath);
                Directory.CreateDirectory(Path.GetDirectoryName(screenshotFullPath));
                File.WriteAllBytes(screenshotFullPath, texture.EncodeToPNG());
                return ScreenshotMetricAnalyzer.Analyze(texture);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
                renderTexture.Release();
                UnityEngine.Object.DestroyImmediate(renderTexture);
                UnityEngine.Object.DestroyImmediate(lightObject);
                UnityEngine.Object.DestroyImmediate(cameraObject);
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static string ToProjectPath(string projectRelativePath)
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", projectRelativePath));
        }
    }
}

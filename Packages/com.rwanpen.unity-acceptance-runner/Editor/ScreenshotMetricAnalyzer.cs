using System;
using UnityEngine;

namespace UnityAcceptanceRunner.Editor
{
    public readonly struct ScreenshotMetrics
    {
        public ScreenshotMetrics(float brightness, float variance, int sampledPixels)
        {
            Brightness = brightness;
            Variance = variance;
            SampledPixels = sampledPixels;
        }

        public float Brightness { get; }
        public float Variance { get; }
        public int SampledPixels { get; }
    }

    public static class ScreenshotMetricAnalyzer
    {
        public static ScreenshotMetrics Analyze(Texture2D texture, int maxSamples = 60000)
        {
            if (texture == null)
            {
                throw new ArgumentNullException(nameof(texture));
            }

            var pixels = texture.GetPixels32();
            if (pixels.Length == 0)
            {
                return new ScreenshotMetrics(0f, 0f, 0);
            }

            var stride = Math.Max(1, pixels.Length / Math.Max(1, maxSamples));
            var sampleCount = 0;
            double brightnessSum = 0;
            double brightnessSquaredSum = 0;

            for (var i = 0; i < pixels.Length; i += stride)
            {
                var pixel = pixels[i];
                var brightness = (0.2126 * pixel.r + 0.7152 * pixel.g + 0.0722 * pixel.b) / 255.0;
                brightnessSum += brightness;
                brightnessSquaredSum += brightness * brightness;
                sampleCount++;
            }

            var average = brightnessSum / sampleCount;
            var variance = Math.Max(0.0, brightnessSquaredSum / sampleCount - average * average);
            return new ScreenshotMetrics((float)average, (float)variance, sampleCount);
        }
    }
}

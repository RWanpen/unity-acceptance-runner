using System;
using System.Collections.Generic;

namespace UnityAcceptanceRunner.Editor
{
    public sealed class AcceptanceSuite
    {
        private readonly List<AcceptanceCheckResult> _results = new List<AcceptanceCheckResult>();

        public AcceptanceSuite(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Acceptance Suite" : name;
            StartedAt = DateTime.Now;
        }

        public string Name { get; }
        public DateTime StartedAt { get; }
        public IReadOnlyList<AcceptanceCheckResult> Results => _results;
        public int PassedCount { get; private set; }
        public int FailedCount { get; private set; }
        public bool Passed => FailedCount == 0;

        public void Check(string name, bool condition, string detail = "")
        {
            var result = new AcceptanceCheckResult(name, condition, detail);
            _results.Add(result);
            if (condition)
            {
                PassedCount++;
            }
            else
            {
                FailedCount++;
            }
        }
    }
}

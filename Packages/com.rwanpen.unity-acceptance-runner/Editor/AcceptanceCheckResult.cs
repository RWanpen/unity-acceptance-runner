namespace UnityAcceptanceRunner.Editor
{
    public readonly struct AcceptanceCheckResult
    {
        public AcceptanceCheckResult(string name, bool passed, string detail)
        {
            Name = name ?? string.Empty;
            Passed = passed;
            Detail = detail ?? string.Empty;
        }

        public string Name { get; }
        public bool Passed { get; }
        public string Detail { get; }
    }
}

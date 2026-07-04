namespace DesiArchitect.DesignPatterns.Strategy.After;

// Same vault, same missing PhonePe key as the Before demo - but here each strategy
// loads ONLY its own key, in its own constructor. The simulated failure is enabled
// only by the Strategy demo, so other demos can reuse these strategy classes safely.
internal static class PaymentKeyVault
{
    private static readonly AsyncLocal<bool> StrategyDemoSimulation = new();

    public static IDisposable SimulateStrategyBlastRadius()
    {
        var previous = StrategyDemoSimulation.Value;
        StrategyDemoSimulation.Value = true;
        return new SimulationScope(previous);
    }

    public static string LoadKey(string method)
    {
        if (StrategyDemoSimulation.Value &&
            Environment.GetEnvironmentVariable("SIMULATE_BLAST_RADIUS") == "1" &&
            method == "PhonePe")
            throw new InvalidOperationException($"Missing vault credential: {method} (prod deploy forgot to add key)");

        return $"sk-{method.ToLowerInvariant()}-demo-key";
    }

    private sealed class SimulationScope(bool previous) : IDisposable
    {
        public void Dispose() => StrategyDemoSimulation.Value = previous;
    }
}

namespace DesiArchitect.DesignPatterns.Strategy.After;

// Same vault, same missing PhonePe key as the Before demo - but here each strategy
// loads ONLY its own key, in its own constructor. Set SIMULATE_BLAST_RADIUS=1 to replay
// the Friday incident: PhonePe's construction throws, yet UPI and Razorpay never touch
// that key, so they stay up. Isolation contains the blast radius.
internal static class PaymentKeyVault
{
    public static string LoadKey(string method)
    {
        if (Environment.GetEnvironmentVariable("SIMULATE_BLAST_RADIUS") == "1" && method == "PhonePe")
            throw new InvalidOperationException($"Missing vault credential: {method} (prod deploy forgot to add key)");

        return $"sk-{method.ToLowerInvariant()}-demo-key";
    }
}

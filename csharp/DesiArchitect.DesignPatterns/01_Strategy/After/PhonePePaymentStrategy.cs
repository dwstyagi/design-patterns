using DesiArchitect.DesignPatterns.Shared;

namespace DesiArchitect.DesignPatterns.Strategy.After;

public class PhonePePaymentStrategy : IPaymentStrategy
{
    // Loads only the PhonePe key. Under SIMULATE_BLAST_RADIUS=1 this throws here - and ONLY
    // here. UPI and Razorpay never load this key, so the failure can't spread to them.
    private readonly string _apiKey = PaymentKeyVault.LoadKey("PhonePe");

    public PaymentResult Pay(decimal amount)
    {
        Console.WriteLine($"  [After] PhonePe payment of ₹{amount} processed via PhonePe gateway | key {_apiKey[..8]}...");
        return new PaymentResult(true, "PhonePe payment successful");
    }
}

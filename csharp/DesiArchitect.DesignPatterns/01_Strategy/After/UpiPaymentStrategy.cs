using DesiArchitect.DesignPatterns.Shared;

namespace DesiArchitect.DesignPatterns.Strategy.After;

public class UpiPaymentStrategy : IPaymentStrategy
{
    // Loads only the UPI key, in this strategy's own constructor - isolated from the others.
    private readonly string _apiKey = PaymentKeyVault.LoadKey("UPI");

    public PaymentResult Pay(decimal amount)
    {
        Console.WriteLine($"  [After] UPI payment of ₹{amount} processed via NPCI gateway | key {_apiKey[..8]}...");
        return new PaymentResult(true, "UPI payment successful");
    }
}

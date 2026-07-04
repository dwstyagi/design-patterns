using DesiArchitect.DesignPatterns.Shared;

namespace DesiArchitect.DesignPatterns.Strategy.After;

public class RazorpayPaymentStrategy : IPaymentStrategy
{
    // Loads only the Razorpay key, in this strategy's own constructor - isolated from the others.
    private readonly string _apiKey = PaymentKeyVault.LoadKey("Razorpay");

    public PaymentResult Pay(decimal amount)
    {
        Console.WriteLine($"  [After] Razorpay payment of ₹{amount} processed via Razorpay API | key {_apiKey[..8]}...");
        return new PaymentResult(true, "Razorpay payment successful");
    }
}

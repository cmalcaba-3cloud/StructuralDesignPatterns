namespace AdapterPattern.Modern;

public class ModernPaymentProcessor : IPaymentProcessor
{
    public string ProcessPayment(decimal amount, string currency)
    {
        return $"Modern processor: Paid {amount} {currency}";
    }
}

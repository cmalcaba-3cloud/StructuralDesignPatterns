using AdapterPattern.Others;
using AdapterPattern.Modern;

namespace AdapterPattern.Adapters;

public class GCashPaymentAdapter : IPaymentProcessor
{
    private readonly GCashPaymentSystem _gCashSystem;

    public GCashPaymentAdapter(GCashPaymentSystem gCashSystem)
    {
        _gCashSystem = gCashSystem;
    }

    public string ProcessPayment(decimal amount, string currency)
    {
        // Adapter converts modern interface to GCash system call
        // For simplicity, assuming conversion rate of 1:1 for USD
        double amountInDollars = (double)amount;
        string result = _gCashSystem.MakePayment(amountInDollars);
        return $"[Adapter] {result} (original: {amount} {currency})";
    }
}

using AdapterPattern.Legacy;
using AdapterPattern.Modern;

namespace AdapterPattern.Adapters;

public class LegacyPaymentAdapter : IPaymentProcessor
{
    private readonly LegacyPaymentSystem _legacySystem;

    public LegacyPaymentAdapter(LegacyPaymentSystem legacySystem)
    {
        _legacySystem = legacySystem;
    }

    public string ProcessPayment(decimal amount, string currency)
    {
        // Adapter converts modern interface to legacy system call
        // For simplicity, assuming conversion rate of 1:1 for USD
        double amountInDollars = (double)amount;
        string result = _legacySystem.MakePayment(amountInDollars);
        return $"[Adapter] {result} (original: {amount} {currency})";
    }
}

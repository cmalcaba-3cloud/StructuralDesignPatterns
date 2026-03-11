namespace AdapterPattern.Legacy;

public class LegacyPaymentSystem
{
    public string MakePayment(double amountInDollars)
    {
        return $"Legacy system: Processed ${amountInDollars:F2}";
    }
}

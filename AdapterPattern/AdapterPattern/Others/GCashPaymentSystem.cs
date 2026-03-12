namespace AdapterPattern.Others;

public class GCashPaymentSystem
{
    public string MakePayment(double amountInDollars)
    {
        return $"GCash system: Processed ${amountInDollars:F2}";
    }
}

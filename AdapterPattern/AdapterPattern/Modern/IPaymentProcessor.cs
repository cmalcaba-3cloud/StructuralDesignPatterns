namespace AdapterPattern.Modern;

public interface IPaymentProcessor
{
    string ProcessPayment(decimal amount, string currency);
}

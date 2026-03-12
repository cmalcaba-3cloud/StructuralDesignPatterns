namespace CompositePattern.Components;

public interface IInvoiceComponent
{
    decimal GetTotal();
    void Print(string indent = "");
}

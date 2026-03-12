using CompositePattern.Components;

namespace CompositePattern.InvoiceSystem;

public class InvoiceItem : IInvoiceComponent
{
    private readonly string _name;
    private readonly decimal _price;

    public InvoiceItem(string name, decimal price)
    {
        _name = name;
        _price = price;
    }

    public string GetName() => _name;

    public decimal GetTotal() => _price;

    public void Print(string indent = "")
    {
        Console.WriteLine($"{indent}- {_name} (${_price:C})");
    }
}

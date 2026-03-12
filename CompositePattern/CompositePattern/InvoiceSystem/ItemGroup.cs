using CompositePattern.Components;

namespace CompositePattern.InvoiceSystem;

public class ItemGroup : IInvoiceComponent
{
    private readonly string _name;
    private readonly List<IInvoiceComponent> _children = new();

    public ItemGroup(string name)
    {
        _name = name;
    }

    public void Add(IInvoiceComponent component)
    {
        _children.Add(component);
    }

    public void Remove(IInvoiceComponent component)
    {
        _children.Remove(component);
    }

    public string GetName() => _name;

    public decimal GetTotal()
    {
        return _children.Sum(child => child.GetTotal());
    }

    public void Print(string indent = "")
    {
        Console.WriteLine($"{indent}+ {_name} (Total: ${GetTotal():C})");
        foreach (var child in _children)
        {
            child.Print(indent + "  ");
        }
    }
}

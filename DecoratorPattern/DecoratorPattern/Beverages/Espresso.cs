using DecoratorPattern.Components;

namespace DecoratorPattern.Beverages;

public class Espresso : IBeverage
{
    public string GetDescription() => "Espresso";
    public decimal GetCost() => 1.99m;
}

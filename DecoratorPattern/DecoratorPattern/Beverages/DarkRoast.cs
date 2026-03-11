using DecoratorPattern.Components;

namespace DecoratorPattern.Beverages;

public class DarkRoast : IBeverage
{
    public string GetDescription() => "Dark Roast Coffee";
    public decimal GetCost() => 0.99m;
}

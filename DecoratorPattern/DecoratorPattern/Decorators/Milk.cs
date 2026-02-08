using DecoratorPattern.Components;

namespace DecoratorPattern.Decorators;

public class Milk : BeverageDecorator
{
    public Milk(IBeverage beverage) : base(beverage)
    {
    }

    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Milk";
    }

    public override decimal GetCost()
    {
        return _beverage.GetCost() + 0.50m;
    }
}

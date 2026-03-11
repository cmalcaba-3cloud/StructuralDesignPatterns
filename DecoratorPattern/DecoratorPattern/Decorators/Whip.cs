using DecoratorPattern.Components;

namespace DecoratorPattern.Decorators;

public class Whip : BeverageDecorator
{
    public Whip(IBeverage beverage) : base(beverage)
    {
    }

    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Whipped Cream";
    }

    public override decimal GetCost()
    {
        return _beverage.GetCost() + 0.30m;
    }
}

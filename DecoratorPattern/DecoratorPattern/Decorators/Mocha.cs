using DecoratorPattern.Components;

namespace DecoratorPattern.Decorators;

public class Mocha : BeverageDecorator
{
    public Mocha(IBeverage beverage) : base(beverage)
    {
    }

    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Mocha";
    }

    public override decimal GetCost()
    {
        return _beverage.GetCost() + 0.70m;
    }
}

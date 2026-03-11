using DecoratorPattern.Beverages;
using DecoratorPattern.Components;
using DecoratorPattern.Decorators;

Console.WriteLine("== Decorator Pattern: Beverage Shop ==\n");

// Order a plain espresso
IBeverage espresso = new Espresso();
Console.WriteLine($"{espresso.GetDescription()} = ${espresso.GetCost():F2}");

// Order a dark roast with milk and mocha
IBeverage darkRoast = new DarkRoast();
darkRoast = new Milk(darkRoast);
darkRoast = new Mocha(darkRoast);
Console.WriteLine($"{darkRoast.GetDescription()} = ${darkRoast.GetCost():F2}");

// Order an espresso with double mocha and whipped cream
IBeverage fancyEspresso = new Espresso();
fancyEspresso = new Mocha(fancyEspresso);
fancyEspresso = new Mocha(fancyEspresso);
fancyEspresso = new Whip(fancyEspresso);
Console.WriteLine($"{fancyEspresso.GetDescription()} = ${fancyEspresso.GetCost():F2}");

Console.WriteLine("\n-- Decorators add functionality dynamically! --");

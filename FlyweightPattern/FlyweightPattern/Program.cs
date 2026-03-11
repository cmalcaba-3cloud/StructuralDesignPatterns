using FlyweightPattern;
using FlyweightPattern.Factory;

Console.WriteLine("== Flyweight Pattern: Forest Rendering ==\n");

var forest = new List<Tree>();

// Plant many trees - notice only a few TreeType objects are created
Console.WriteLine("Planting trees...");
forest.Add(new Tree(1, 1, TreeFactory.GetTreeType("Oak", "Green", "Rough")));
forest.Add(new Tree(2, 3, TreeFactory.GetTreeType("Pine", "Green", "Smooth")));
forest.Add(new Tree(5, 5, TreeFactory.GetTreeType("Oak", "Green", "Rough")));
forest.Add(new Tree(8, 2, TreeFactory.GetTreeType("Pine", "Green", "Smooth")));
forest.Add(new Tree(3, 7, TreeFactory.GetTreeType("Birch", "White", "Smooth")));
forest.Add(new Tree(10, 10, TreeFactory.GetTreeType("Oak", "Green", "Rough")));
forest.Add(new Tree(15, 8, TreeFactory.GetTreeType("Birch", "White", "Smooth")));
forest.Add(new Tree(12, 5, TreeFactory.GetTreeType("Pine", "Green", "Smooth")));

Console.WriteLine($"\n-- Created {forest.Count} tree instances --");
Console.WriteLine($"-- But only {TreeFactory.GetTreeTypeCount()} TreeType objects (Flyweights) --");

Console.WriteLine("\nDrawing forest:");
foreach (var tree in forest)
{
    tree.Draw();
}

Console.WriteLine("\n-- Flyweight pattern saves memory by sharing common state! --");

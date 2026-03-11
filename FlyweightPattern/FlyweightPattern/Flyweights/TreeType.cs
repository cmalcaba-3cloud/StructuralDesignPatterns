namespace FlyweightPattern.Flyweights;

// Concrete Flyweight - stores intrinsic state (shared)
public class TreeType : ITreeType
{
    private readonly string _name;
    private readonly string _color;
    private readonly string _texture;

    public TreeType(string name, string color, string texture)
    {
        _name = name;
        _color = color;
        _texture = texture;
        Console.WriteLine($"[TreeType Created] {name} - {color} - {texture}");
    }

    public void Draw(int x, int y)
    {
        // x, y are extrinsic state (unique per tree)
        Console.WriteLine($"Drawing {_name} tree ({_color}, {_texture}) at ({x}, {y})");
    }
}

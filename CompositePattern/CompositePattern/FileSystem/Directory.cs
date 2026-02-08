using CompositePattern.Components;

namespace CompositePattern.FileSystem;

public class Directory : IFileSystemComponent
{
    private readonly string _name;
    private readonly List<IFileSystemComponent> _children = new();

    public Directory(string name)
    {
        _name = name;
    }

    public void Add(IFileSystemComponent component)
    {
        _children.Add(component);
    }

    public void Remove(IFileSystemComponent component)
    {
        _children.Remove(component);
    }

    public string GetName() => _name;

    public int GetSize()
    {
        return _children.Sum(child => child.GetSize());
    }

    public void Display(int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth * 2)}📁 {_name}/ (Total: {GetSize()} KB)");
        foreach (var child in _children)
        {
            child.Display(depth + 1);
        }
    }
}

using CompositePattern.Components;

namespace CompositePattern.FileSystem;

public class File : IFileSystemComponent
{
    private readonly string _name;
    private readonly int _size;

    public File(string name, int size)
    {
        _name = name;
        _size = size;
    }

    public string GetName() => _name;

    public int GetSize() => _size;

    public void Display(int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth * 2)}📄 {_name} ({_size} KB)");
    }
}

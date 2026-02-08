namespace CompositePattern.Components;

public interface IFileSystemComponent
{
    string GetName();
    int GetSize();
    void Display(int depth = 0);
}

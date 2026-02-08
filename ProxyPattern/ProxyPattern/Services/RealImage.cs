namespace ProxyPattern.Services;

public class RealImage : IImage
{
    private readonly string _filename;

    public RealImage(string filename)
    {
        _filename = filename;
        LoadFromDisk();
    }

    private void LoadFromDisk()
    {
        Console.WriteLine($"[RealImage] Loading image from disk: {_filename}");
        // Simulate expensive operation
        Thread.Sleep(1000);
        Console.WriteLine($"[RealImage] Image loaded: {_filename}");
    }

    public void Display()
    {
        Console.WriteLine($"[RealImage] Displaying: {_filename}");
    }
}

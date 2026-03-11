using ProxyPattern.Services;

namespace ProxyPattern.Proxies;

public class ImageProxy : IImage
{
    private readonly string _filename;
    private RealImage? _realImage;

    public ImageProxy(string filename)
    {
        _filename = filename;
        Console.WriteLine($"[ImageProxy] Created proxy for: {_filename}");
    }

    public void Display()
    {
        // Lazy loading - only create RealImage when needed
        if (_realImage == null)
        {
            Console.WriteLine($"[ImageProxy] First access - creating real image");
            _realImage = new RealImage(_filename);
        }
        else
        {
            Console.WriteLine($"[ImageProxy] Using cached image");
        }

        _realImage.Display();
    }
}

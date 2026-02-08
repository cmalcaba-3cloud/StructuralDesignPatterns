using ProxyPattern.Proxies;
using ProxyPattern.Services;

Console.WriteLine("== Proxy Pattern: Image Viewer ==\n");

Console.WriteLine("Creating image proxies (not loading yet)...");
IImage image1 = new ImageProxy("photo1.jpg");
IImage image2 = new ImageProxy("photo2.jpg");

Console.WriteLine("\n-- First display of image1 (will load from disk) --");
image1.Display();

Console.WriteLine("\n-- Second display of image1 (uses cached version) --");
image1.Display();

Console.WriteLine("\n-- First display of image2 (will load from disk) --");
image2.Display();

Console.WriteLine("\n-- Proxy pattern enables lazy loading and caching! --");

using FacadePattern.Subsystems;

namespace FacadePattern.Facade;

public class HomeTheaterFacade
{
    private readonly Amplifier _amp;
    private readonly DVDPlayer _dvd;
    private readonly Projector _projector;
    private readonly Lights _lights;

    public HomeTheaterFacade(Amplifier amp, DVDPlayer dvd, Projector projector, Lights lights)
    {
        _amp = amp;
        _dvd = dvd;
        _projector = projector;
        _lights = lights;
    }

    public void WatchMovie(string movie)
    {
        Console.WriteLine("\n=== Get ready to watch a movie... ===");
        _lights.Dim(10);
        _projector.On();
        _projector.WideScreenMode();
        _amp.On();
        _amp.SetSurroundSound();
        _amp.SetVolume(5);
        _dvd.On();
        _dvd.Play(movie);
        Console.WriteLine("=== Enjoy your movie! ===\n");
    }

    public void EndMovie()
    {
        Console.WriteLine("\n=== Shutting down the theater... ===");
        _dvd.Stop();
        _dvd.Eject();
        _dvd.Off();
        _amp.Off();
        _projector.Off();
        _lights.On();
        Console.WriteLine("=== Theater is shut down. ===\n");
    }
}

using BridgePattern.Implementations;

namespace BridgePattern.Devices;

public class BridgeTelevision : IDevice
{
    private bool _on;
    private int _volume = 50;

    public void TurnOn()
    {
        _on = true;
        Console.WriteLine("Bridge TV is now ON");
    }

    public void TurnOff()
    {
        _on = false;
        Console.WriteLine("Bridge TV is now OFF");
    }

    public void SetVolume(int percent)
    {
        _volume = Math.Clamp(percent, 0, 100);
        Console.WriteLine($"Bridge TV volume set to {_volume}%");
    }

    public int GetVolume() => _volume;

    public bool IsEnabled() => _on;
}
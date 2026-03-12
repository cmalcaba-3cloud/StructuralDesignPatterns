namespace NoBridgePattern.Devices;

public class Television
{
    private bool _on;
    private int _volume = 50;
    private int _channel = 1;
    private int _hdmiInput = 0;

    public void TurnOn()
    {
        _on = true;
        Console.WriteLine("TV is now ON");
    }

    public void TurnOff()
    {
        _on = false;
        Console.WriteLine("TV is now OFF");
    }

    public void SetVolume(int percent)
    {
        _volume = Math.Clamp(percent, 0, 100);
        Console.WriteLine($"TV volume set to {_volume}%");
    }

    public int GetVolume() => _volume;

    public bool IsEnabled() => _on;

    // TV-specific functionality
    public void SetChannel(int channel)
    {
        _channel = Math.Clamp(channel, 1, 999);
        Console.WriteLine($"TV channel changed to {_channel}");
    }

    public int GetChannel() => _channel;

    public void SetHDMIInput(int input)
    {
        _hdmiInput = Math.Clamp(input, 1, 4);
        Console.WriteLine($"TV switched to HDMI {_hdmiInput}");
    }

    public int GetHDMIInput() => _hdmiInput;
}

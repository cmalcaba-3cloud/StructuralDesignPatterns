using BridgePattern.Implementations;

namespace BridgePattern.Abstractions;

public class AdvancedRemoteControl : RemoteControl
{
    public AdvancedRemoteControl(IDevice device) : base(device)
    {
    }

    public void Mute()
    {
        Console.WriteLine("Advanced remote: Muting device");
        _device.SetVolume(0);
    }

    public void SetVolumeDirectly(int percent)
    {
        Console.WriteLine($"Advanced remote: Setting volume to {percent}%");
        _device.SetVolume(percent);
    }
}

using NoBridgePattern.Devices;

namespace NoBridgePattern.RemoteControls;

public class AdvancedTVRemoteControl : TVRemoteControl
{
    public AdvancedTVRemoteControl(Television tv) : base(tv)
    {
    }

    public void Mute()
    {
        Console.WriteLine("Advanced TV remote: Muting TV");
        _tv.SetVolume(0);
    }

    public void SetVolumeDirectly(int percent)
    {
        Console.WriteLine($"Advanced TV remote: Setting volume to {percent}%");
        _tv.SetVolume(percent);
    }

    public void SwitchToHDMI(int input)
    {
        Console.WriteLine($"Advanced TV remote: Switching to HDMI {input}");
        _tv.SetHDMIInput(input);
    }

    public void ChannelUp()
    {
        int currentChannel = _tv.GetChannel();
        _tv.SetChannel(currentChannel + 1);
    }

    public void ChannelDown()
    {
        int currentChannel = _tv.GetChannel();
        _tv.SetChannel(currentChannel - 1);
    }
}
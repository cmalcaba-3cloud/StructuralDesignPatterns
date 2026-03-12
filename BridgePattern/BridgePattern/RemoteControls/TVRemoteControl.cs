using NoBridgePattern.Devices;

namespace NoBridgePattern.RemoteControls;

public class TVRemoteControl
{
    protected Television _tv;

    public TVRemoteControl(Television tv)
    {
        _tv = tv;
    }

    public virtual void TogglePower()
    {
        if (_tv.IsEnabled())
        {
            _tv.TurnOff();
        }
        else
        {
            _tv.TurnOn();
        }
    }

    public virtual void VolumeUp()
    {
        int currentVolume = _tv.GetVolume();
        _tv.SetVolume(currentVolume + 10);
    }

    public virtual void VolumeDown()
    {
        int currentVolume = _tv.GetVolume();
        _tv.SetVolume(currentVolume - 10);
    }

    public virtual void ChangeChannel(int channel)
    {
        _tv.SetChannel(channel);
    }
}
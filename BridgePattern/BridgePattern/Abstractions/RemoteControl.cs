using BridgePattern.Implementations;

namespace BridgePattern.Abstractions;

public class RemoteControl
{
    protected IDevice _device;

    public RemoteControl(IDevice device)
    {
        _device = device;
    }

    public virtual void TogglePower()
    {
        if (_device.IsEnabled())
        {
            _device.TurnOff();
        }
        else
        {
            _device.TurnOn();
        }
    }

    public virtual void VolumeUp()
    {
        int currentVolume = _device.GetVolume();
        _device.SetVolume(currentVolume + 10);
    }

    public virtual void VolumeDown()
    {
        int currentVolume = _device.GetVolume();
        _device.SetVolume(currentVolume - 10);
    }
}

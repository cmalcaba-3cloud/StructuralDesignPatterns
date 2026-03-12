using NoBridgePattern.Devices;

namespace NoBridgePattern.RemoteControls;

public class RadioRemoteControl
{
    protected Radio _radio;

    public RadioRemoteControl(Radio radio)
    {
        _radio = radio;
    }

    public virtual void TogglePower()
    {
        if (_radio.IsEnabled())
        {
            _radio.TurnOff();
        }
        else
        {
            _radio.TurnOn();
        }
    }

    public virtual void VolumeUp()
    {
        int currentVolume = _radio.GetVolume();
        _radio.SetVolume(currentVolume + 10);
    }

    public virtual void VolumeDown()
    {
        int currentVolume = _radio.GetVolume();
        _radio.SetVolume(currentVolume - 10);
    }

    public virtual void ChangeFrequency(double frequency)
    {
        _radio.SetFrequency(frequency);
    }

    public virtual void NextFrequency()
    {
        double currentFrequency = _radio.GetFrequency();
        _radio.SetFrequency(currentFrequency + 0.1);
    }

    public virtual void PreviousFrequency()
    {
        double currentFrequency = _radio.GetFrequency();
        _radio.SetFrequency(currentFrequency - 0.1);
    }
}
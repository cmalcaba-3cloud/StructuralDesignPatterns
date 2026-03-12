using NoBridgePattern.Devices;

namespace NoBridgePattern.RemoteControls;

public class AdvancedRadioRemoteControl : RadioRemoteControl
{
    public AdvancedRadioRemoteControl(Radio radio) : base(radio)
    {
    }

    public void Mute()
    {
        Console.WriteLine("Advanced radio remote: Muting radio");
        _radio.SetVolume(0);
    }

    public void SetVolumeDirectly(int percent)
    {
        Console.WriteLine($"Advanced radio remote: Setting volume to {percent}%");
        _radio.SetVolume(percent);
    }

    public void SetPreset(int presetNumber, double frequency)
    {
        Console.WriteLine($"Advanced radio remote: Setting preset {presetNumber}");
        _radio.SetPreset(presetNumber, frequency);
    }

    public void RecallPreset(int presetNumber)
    {
        Console.WriteLine($"Advanced radio remote: Recalling preset {presetNumber}");
        _radio.RecallPreset(presetNumber);
    }

    public void ScanFrequencies()
    {
        Console.WriteLine("Advanced radio remote: Auto-scanning for stations...");
        // Simple simulation of scanning
        for (double freq = 87.5; freq <= 108.0; freq += 0.1)
        {
            if (freq % 2.0 < 0.1) // Simulate finding stations every 2 MHz
            {
                Console.WriteLine($"  Found station at {freq:F1} FM");
                _radio.SetFrequency(freq);
                break;
            }
        }
    }
}
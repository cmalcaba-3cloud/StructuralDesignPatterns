namespace NoBridgePattern.Devices;

public class Radio
{
    private bool _on;
    private int _volume = 30;
    private double _frequency = 87.5;
    private List<double> _presets = new List<double>(new double[10]); // 10 preset slots

    public void TurnOn()
    {
        _on = true;
        Console.WriteLine("Radio is now ON");
    }

    public void TurnOff()
    {
        _on = false;
        Console.WriteLine("Radio is now OFF");
    }

    public void SetVolume(int percent)
    {
        _volume = Math.Clamp(percent, 0, 100);
        Console.WriteLine($"Radio volume set to {_volume}%");
    }

    public int GetVolume() => _volume;

    public bool IsEnabled() => _on;

    // Radio-specific functionality
    public void SetFrequency(double frequency)
    {
        _frequency = Math.Clamp(frequency, 87.5, 108.0);
        Console.WriteLine($"Radio frequency set to {_frequency:F1} FM");
    }

    public double GetFrequency() => _frequency;

    public void SetPreset(int presetNumber, double frequency)
    {
        if (presetNumber >= 1 && presetNumber <= 10)
        {
            _presets[presetNumber - 1] = frequency;
            Console.WriteLine($"Preset {presetNumber} set to {frequency:F1} FM");
        }
    }

    public void RecallPreset(int presetNumber)
    {
        if (presetNumber >= 1 && presetNumber <= 10 && _presets[presetNumber - 1] > 0)
        {
            SetFrequency(_presets[presetNumber - 1]);
            Console.WriteLine($"Recalled preset {presetNumber}");
        }
        else
        {
            Console.WriteLine($"Preset {presetNumber} is empty");
        }
    }
}

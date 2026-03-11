namespace FacadePattern.Subsystems;

public class Amplifier
{
    public void On()
    {
        Console.WriteLine("Amplifier: Turning on");
    }

    public void Off()
    {
        Console.WriteLine("Amplifier: Turning off");
    }

    public void SetVolume(int level)
    {
        Console.WriteLine($"Amplifier: Setting volume to {level}");
    }

    public void SetSurroundSound()
    {
        Console.WriteLine("Amplifier: Setting surround sound mode");
    }
}

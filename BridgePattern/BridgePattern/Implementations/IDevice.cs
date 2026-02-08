namespace BridgePattern.Implementations;

public interface IDevice
{
    void TurnOn();
    void TurnOff();
    void SetVolume(int percent);
    int GetVolume();
    bool IsEnabled();
}

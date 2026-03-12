using BridgePattern.Abstractions;
using BridgePattern.Devices;
using NoBridgePattern.Devices;
using NoBridgePattern.RemoteControls;

Console.WriteLine("========================================");
Console.WriteLine("DESIGN PATTERN COMPARISON");
Console.WriteLine("========================================");

Console.WriteLine("\n== BRIDGE PATTERN IMPLEMENTATION ==");
Console.WriteLine("Abstraction separated from implementation");
Console.WriteLine("Flexible runtime device switching\n");

var bridgeTv = new BridgeTelevision();
var bridgeRadio = new BridgeRadio();

Console.WriteLine("-- Basic Remote with Bridge TV --");
var basicRemote = new RemoteControl(bridgeTv);
basicRemote.TogglePower();
basicRemote.VolumeUp();
basicRemote.VolumeDown();

Console.WriteLine("\n-- Advanced Remote with Bridge Radio --");
var advancedRemote = new AdvancedRemoteControl(bridgeRadio);
advancedRemote.TogglePower();
advancedRemote.SetVolumeDirectly(75);
advancedRemote.Mute();

Console.WriteLine("\n-- Same Advanced Remote now controls Bridge TV --");
var advancedTvRemote = new AdvancedRemoteControl(bridgeTv);
advancedTvRemote.TogglePower();
advancedTvRemote.SetVolumeDirectly(100);

Console.WriteLine("\n\n== NO BRIDGE PATTERN IMPLEMENTATION ==");
Console.WriteLine("Direct coupling between remotes and devices");
Console.WriteLine("Device-specific functionality\n");

var tv = new Television();
var radio = new Radio();

Console.WriteLine("-- TV Remote with TV --");
var tvRemote = new TVRemoteControl(tv);
tvRemote.TogglePower();
tvRemote.VolumeUp();
tvRemote.VolumeDown();
tvRemote.ChangeChannel(5);

Console.WriteLine("\n-- Radio Remote with Radio --");
var radioRemote = new RadioRemoteControl(radio);
radioRemote.TogglePower();
radioRemote.VolumeUp();
radioRemote.ChangeFrequency(101.5);

Console.WriteLine("\n-- Advanced TV Remote --");
var advancedTvRemoteNoBridge = new AdvancedTVRemoteControl(tv);
advancedTvRemoteNoBridge.TogglePower();
advancedTvRemoteNoBridge.SetVolumeDirectly(100);
advancedTvRemoteNoBridge.SwitchToHDMI(1);

Console.WriteLine("\n-- Advanced Radio Remote --");
var advancedRadioRemoteNoBridge = new AdvancedRadioRemoteControl(radio);
advancedRadioRemoteNoBridge.TogglePower();
advancedRadioRemoteNoBridge.SetVolumeDirectly(75);
advancedRadioRemoteNoBridge.SetPreset(3, 95.5);

Console.WriteLine("\n========================================");
Console.WriteLine("PATTERN COMPARISON SUMMARY:");
Console.WriteLine("Bridge Pattern: Flexible, runtime switching");
Console.WriteLine("No Bridge Pattern: Simple, device-specific");
Console.WriteLine("========================================");

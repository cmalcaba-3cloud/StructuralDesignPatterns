using BridgePattern.Abstractions;
using BridgePattern.Devices;

Console.WriteLine("== Bridge Pattern: Remote Control & Devices ==\n");

var tv = new Television();
var radio = new Radio();

Console.WriteLine("-- Basic Remote with TV --");
var basicRemote = new RemoteControl(tv);
basicRemote.TogglePower();
basicRemote.VolumeUp();
basicRemote.VolumeDown();

Console.WriteLine("\n-- Advanced Remote with Radio --");
var advancedRemote = new AdvancedRemoteControl(radio);
advancedRemote.TogglePower();
advancedRemote.SetVolumeDirectly(75);
advancedRemote.Mute();

Console.WriteLine("\n-- Same Advanced Remote now controls TV --");
var advancedTvRemote = new AdvancedRemoteControl(tv);
advancedTvRemote.TogglePower();
advancedTvRemote.SetVolumeDirectly(100);

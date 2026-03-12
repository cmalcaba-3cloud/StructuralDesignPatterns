# Bridge Pattern vs Direct Implementation Comparison

This project demonstrates two different approaches to implementing remote control functionality for electronic devices.

## Bridge Pattern Implementation

### Structure
- **Abstraction Layer**: `RemoteControl` and `AdvancedRemoteControl`
- **Implementation Interface**: `IDevice`  
- **Concrete Implementations**: `BridgeTelevision`, `BridgeRadio`

### Key Files
- `Abstractions/RemoteControl.cs` - Base remote abstraction
- `Abstractions/AdvancedRemoteControl.cs` - Extended remote functionality
- `Implementations/IDevice.cs` - Device interface
- `Devices/BridgeTelevision.cs` - Bridge pattern TV implementation
- `Devices/BridgeRadio.cs` - Bridge pattern Radio implementation

### Characteristics
✅ **Flexible**: Any remote can control any device  
✅ **Runtime switching**: Can change device without changing remote  
✅ **Open/Closed Principle**: Easy to add new devices or remotes  
✅ **Decoupling**: Abstraction and implementation evolve independently  

❌ **Complex**: More classes and interfaces  
❌ **Overhead**: Extra abstraction layer  
❌ **Generic**: Cannot access device-specific features easily  

## Direct Implementation (No Bridge Pattern)

### Structure
- **Device Classes**: `Television`, `Radio` with device-specific methods
- **Remote Classes**: Device-specific remotes (`TVRemoteControl`, `RadioRemoteControl`)

### Key Files
- `RemoteControls/TVRemoteControl.cs` - TV-specific remote
- `RemoteControls/RadioRemoteControl.cs` - Radio-specific remote
- `RemoteControls/AdvancedTVRemoteControl.cs` - Advanced TV remote
- `RemoteControls/AdvancedRadioRemoteControl.cs` - Advanced Radio remote
- `Devices/Television.cs` - TV with channels, HDMI input
- `Devices/Radio.cs` - Radio with frequency, presets

### Characteristics
✅ **Simple**: Direct, straightforward relationships  
✅ **Type-safe**: Compile-time device binding  
✅ **Device-specific**: Full access to device features  
✅ **Performance**: No abstraction overhead  

❌ **Inflexible**: Cannot switch device types at runtime  
❌ **Tight coupling**: Remotes bound to specific device types  
❌ **Duplication**: Similar code across different remote types  
❌ **Scaling**: New device types require new remote classes  

## When to Use Which?

### Use Bridge Pattern When:
- You need runtime flexibility to switch implementations
- You want to hide implementation details from clients
- You plan to frequently add new device types or remote types
- You need to support multiple platforms or variants

### Use Direct Implementation When:
- You have stable, well-defined device types
- You need access to device-specific functionality
- Performance is critical and abstraction overhead matters
- Simplicity and maintainability are more important than flexibility

## Run the Demo

```bash
dotnet run
```

The application will demonstrate both implementations side-by-side, showing:
1. Bridge Pattern with flexible device switching
2. Direct Implementation with device-specific functionality
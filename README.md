# StructuralDesignPatterns
Demonstration for Structural Design Patterns

This repository contains implementations of all seven structural design patterns in C# (.NET 9.0), following the same structure and style as the [CreationalDesignPatterns](https://github.com/cmalcaba-3cloud/CreationalDesignPatterns) repository.

## Structural Design Patterns

Structural patterns explain how to assemble objects and classes into larger structures while keeping these structures flexible and efficient.

### 1. Adapter Pattern
**Location:** `AdapterPattern/`

Allows incompatible interfaces to work together by wrapping an object with an adapter.

**Example:** Payment processing system that adapts a legacy payment system to work with a modern payment interface.

### 2. Bridge Pattern
**Location:** `BridgePattern/`

Separates abstraction from implementation, allowing them to vary independently.

**Example:** Remote control (abstraction) that can work with different devices (implementations) like TV and Radio.

### 3. Composite Pattern
**Location:** `CompositePattern/`

Composes objects into tree structures to represent part-whole hierarchies, allowing clients to treat individual objects and compositions uniformly.

**Example:** File system structure with files and directories, where directories can contain other files and directories.

### 4. Decorator Pattern
**Location:** `DecoratorPattern/`

Attaches additional responsibilities to an object dynamically, providing a flexible alternative to subclassing.

**Example:** Beverage shop where drinks can be decorated with various add-ons (milk, mocha, whipped cream).

### 5. Facade Pattern
**Location:** `FacadePattern/`

Provides a simplified interface to a complex subsystem, making it easier to use.

**Example:** Home theater system that simplifies the operation of multiple components (DVD player, amplifier, projector, lights).

### 6. Flyweight Pattern
**Location:** `FlyweightPattern/`

Minimizes memory usage by sharing as much data as possible with similar objects.

**Example:** Forest rendering where tree type information is shared among multiple tree instances.

### 7. Proxy Pattern
**Location:** `ProxyPattern/`

Provides a placeholder or surrogate for another object to control access to it.

**Example:** Image viewer that uses lazy loading and caching to load images only when needed.

## Running the Examples

Each pattern is in its own directory with a solution file. To run any example:

```bash
cd [PatternName]Pattern/[PatternName]Pattern
dotnet run
```

For example:
```bash
cd AdapterPattern/AdapterPattern
dotnet run
```

## Structure

Each pattern follows a consistent structure:
- **[PatternName]Pattern/** - Solution directory
  - **[PatternName]Pattern.sln** - Solution file
  - **[PatternName]Pattern/** - Project directory
    - Various subdirectories for organizing classes (e.g., Adapters, Services, Components)
    - **Program.cs** - Main program demonstrating the pattern
    - **[PatternName]Pattern.csproj** - Project file

## Requirements

- .NET 9.0 SDK or later

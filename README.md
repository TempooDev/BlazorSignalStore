# BlazorSignalStore

[![NuGet Version](https://img.shields.io/nuget/v/BlazorSignalStore.svg)](https://www.nuget.org/packages/BlazorSignalStore)
[![NuGet Downloads](https://img.shields.io/nuget/dt/BlazorSignalStore.svg)](https://www.nuget.org/packages/BlazorSignalStore)
[![GitHub License](https://img.shields.io/github/license/TempooDev/BlazorSignalStore)](LICENSE)
[![Build Status](https://github.com/TempooDev/BlazorSignalStore/workflows/CI/badge.svg)](https://github.com/TempooDev/BlazorSignalStore/actions)

> A reactive state management library for Blazor applications inspired by Angular Signals

## 🚀 Features

- ✅ **Angular Signals-inspired API** - Familiar reactive patterns for Angular developers
- ✅ **React-like Hooks** - `useSignal()` and function syntax support for React developers  
- ✅ **Automatic UI Updates** - Components re-render automatically when signals change
- ✅ **Computed Signals** - Derived values that update when dependencies change
- ✅ **Type Safe** - Nullable reference types throughout
- ✅ **Dependency Injection** - Native .NET DI integration
- ✅ **Blazor Web App and WebAssembly** - Server, WebAssembly and Auto render modes
- ✅ **.NET 8 and 10 targets** - Trim and AOT analyzers enabled

## Supported versions

| Your app | Package asset | Status |
|----------|---------------|--------|
| .NET 11 | `net10.0` | Supported, checked with the Blazor Web App template |
| .NET 10 (LTS) | `net10.0` | Supported, tested |
| .NET 8 | `net8.0` | Still shipped; .NET 8 itself is out of Microsoft support since 2026-11-10 |

Blazor Web App (Server, WebAssembly and Auto render modes) and standalone Blazor WebAssembly.
Building this repository needs the .NET 10 SDK.

## 📦 Installation

```bash
dotnet add package BlazorSignalStore
```

> This README describes the current source. `SignalComponentBase` is not in the 0.1.1 package; it ships with the next release.

## 🔧 Quick Start

These steps use the `dotnet new blazor` (Blazor Web App) template.

### 1. Create a store

```csharp
// CounterStore.cs
using BlazorSignalStore.Core;

public class CounterStore : StoreBase
{
    public Signal<int> Count { get; } = new(0);
    public Computed<string> Label { get; }

    public CounterStore()
    {
        // Always pass the signals the computation reads: they are what triggers it.
        Label = new Computed<string>(() => $"Count: {Count.Value}", Count);
    }

    public void Increment() => Count.Value++;
}
```

### 2. Register it

```csharp
// Program.cs
using BlazorSignalStore;

builder.Services.AddSignalStore<CounterStore>(); // scoped
```

With WebAssembly or Auto render modes, install the package in the `.Client` project, put the store and
component there, and register the store in **both** `Program.cs` files (prerendering runs on the server).

### 3. Use it in a component

```razor
@* Components/Pages/Signals.razor *@
@page "/signals"
@rendermode InteractiveServer
@using BlazorSignalStore.Core
@inherits SignalComponentBase
@inject CounterStore Store

<p>@label()</p>
<p>Value: @count()</p>
<button @onclick="Store.Increment">+</button>

@code {
    private Func<int> count = default!;
    private Func<string> label = default!;

    protected override void OnInitialized()
    {
        count = this.useSignal(Store.Count);
        label = this.useSignal(Store.Label);
    }
}
```

Add `@using` lines for your store's namespace. Use `InteractiveWebAssembly` or `InteractiveAuto` as your
app requires; without an interactive render mode the page is static and the button does nothing.
(Standalone WebAssembly needs no `@rendermode`.)

## ⚠️ Things that bite

- **Unsubscribing:** inherit `SignalComponentBase`. With a plain `ComponentBase`, `useSignal` still re-renders
  but the subscription lives as long as the store. If you override `Dispose`, call `base.Dispose()`.
- **Collections:** signals compare with `Equals`. Assign a new list instead of mutating the current one.
- **Lifetime:** stores are scoped: one per circuit on Blazor Server, one per tab on WebAssembly. State is not
  carried from prerendering to the interactive instance, nor from Server to WebAssembly in Auto mode.
- **Debugging:** `Store.Count.Subscribe(v => Console.WriteLine(v))` logs every change (dispose the result).

## 💡 Core Concepts

### Signals
Reactive containers that notify subscribers when their value changes:

```csharp
// Create a signal
var signal = new Signal<string>("initial value");

// Subscribe to changes
var subscription = signal.Subscribe(newValue => 
    Console.WriteLine($"Value changed to: {newValue}"));

// Update value (triggers subscribers)
signal.Value = "new value";

// Clean up
subscription.Dispose();
```

### Computed Signals
Derived values that automatically recalculate when dependencies change:

```csharp
var firstName = new Signal<string>("John");
var lastName = new Signal<string>("Doe");

var fullName = new Computed<string>(() => $"{firstName.Value} {lastName.Value}", firstName, lastName);

Console.WriteLine(fullName.Value); // "John Doe"

firstName.Value = "Jane"; 
Console.WriteLine(fullName.Value); // "Jane Doe" (automatically updated)
```

### Blazor Integration
Use the `useSignal` extension method for automatic component re-rendering:

```csharp
@inherits SignalComponentBase
@using BlazorSignalStore.Core
@inject MyStore Store

@code {
    private Func<bool>? isLoading;
    
    protected override void OnInitialized()
    {
        isLoading = this.useSignal(Store.IsLoading);
        
        // Component automatically re-renders when isLoading changes
    }
}
```

## 📋 API Reference

### Signal&lt;T&gt;
- `Value` - Get/set the current value
- `Subscribe(Action<T>)` - Subscribe to value changes
- `Invoke()` and implicit conversion to `T`

### Computed&lt;T&gt;  
- `Value` - Get the computed value (readonly)
- `Subscribe(Action<T>)` - Subscribe to computed value changes
- Constructor takes computation function and dependency signals

### SignalHooks Extensions
- `useSignal<T>(Signal<T>)` - Create a function that triggers component re-renders
- `useSignal<T>(Computed<T>)` - Subscribe to computed signals in components
- Integrates with Blazor component lifecycle

### StoreBase
- Base class for creating organized signal stores
- Inherit from this class to group related signals and computed values

## 🎯 Patterns

### Store-based Architecture
```csharp
public class CounterStore : StoreBase
{
    public Signal<int> Count { get; } = new(0);
    public Computed<string> DisplayText { get; }
    
    public CounterStore()
    {
        DisplayText = new Computed<string>(() => $"Count: {Count.Value}", Count);
    }
}

// In component
@inherits SignalComponentBase
@inject CounterStore Store

<p>@displayText()</p>

@code {
    private Func<string>? displayText;
    
    protected override void OnInitialized()
    {
        displayText = this.useSignal(Store.DisplayText);
    }
}
```

### Computed Dependencies
```csharp
public class ItemStore : StoreBase
{
    public Signal<List<Item>> Items { get; } = new(new());
    public Computed<int> ItemCount { get; }
    public Computed<bool> HasItems { get; }
    
    public ItemStore()
    {
        ItemCount = new Computed<int>(() => Items.Value.Count, Items);
        HasItems = new Computed<bool>(() => ItemCount.Value > 0, ItemCount);
    }
}
```

### Complex State Management
```csharp
public class AppStore : StoreBase
{
    public Signal<User?> CurrentUser { get; } = new(null);
    public Signal<bool> IsLoading { get; } = new(false);
    public Computed<bool> IsAuthenticated { get; }
    
    public AppStore()
    {
        IsAuthenticated = new Computed<bool>(() => CurrentUser.Value != null, CurrentUser);
    }
}
```

## 🏗️ Architecture

BlazorSignalStore is built with:
- **Signal&lt;T&gt;** - Core reactive primitive with subscription management
- **Computed&lt;T&gt;** - Derived state with explicit dependency tracking  
- **useSignal Extensions** - Blazor component integration methods
- **StoreBase** - Base class for organizing related signals
- **SignalComponentBase** - Unsubscribes when the component is disposed
- **Dependency Injection** - Native .NET DI integration via `AddSignalStore<T>()`

## 🧪 Testing

The library includes comprehensive tests covering:
- Core signal functionality 
- Dependency injection integration 
- Computed signal behavior
- Blazor component integration
- Memory leak prevention
- Updates from background threads

Run tests:
```bash
dotnet test
```

## 📚 Documentation

- [Getting Started Guide](docs/getting-started.md)
- [API Reference](docs/api-reference.md)
- [Sample Applications](samples/)

## 🤝 Contributing

Contributions are welcome! Please read our [contribution guidelines](CONTRIBUTING.md).

## 📄 License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for more details.

## 🙏 Acknowledgments

- Inspired by [Angular Signals](https://angular.io/guide/signals)
- Built for the [Blazor](https://blazor.net/) ecosystem
- Follows [React Hooks](https://reactjs.org/docs/hooks-intro.html) patterns

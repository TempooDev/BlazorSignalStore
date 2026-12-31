# Getting Started with BlazorSignalStore

This guide will help you get started with BlazorSignalStore, a reactive state management library for Blazor applications inspired by Angular Signals.

## Supported versions

| Your app | Package asset | Status |
|----------|---------------|--------|
| .NET 11 | `net10.0` | Supported, checked with the Blazor Web App template |
| .NET 10 (LTS) | `net10.0` | Supported, tested |
| .NET 8 | `net8.0` | Still shipped; .NET 8 itself is out of Microsoft support since 2026-11-10 |

Blazor Web App (Server, WebAssembly and Auto render modes) and standalone Blazor WebAssembly.
Building this repository needs the .NET 10 SDK.

## Installation

```bash
dotnet add package BlazorSignalStore
```

> This README describes the current source. `SignalComponentBase` is not in the 0.1.1 package; it ships with the next release.

## Quick Start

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

## Things that bite

- **Unsubscribing:** inherit `SignalComponentBase`. With a plain `ComponentBase`, `useSignal` still re-renders
  but the subscription lives as long as the store. If you override `Dispose`, call `base.Dispose()`.
- **Collections:** signals compare with `Equals`. Assign a new list instead of mutating the current one.
- **Lifetime:** stores are scoped: one per circuit on Blazor Server, one per tab on WebAssembly. State is not
  carried from prerendering to the interactive instance, nor from Server to WebAssembly in Auto mode.
- **Debugging:** `Store.Count.Subscribe(v => Console.WriteLine(v))` logs every change (dispose the result).

## Core Concepts

### Signals

Signals are reactive containers that notify subscribers when their value changes:

```csharp
// Create a signal
var message = new Signal<string>("Hello World");

// Subscribe to changes
var subscription = message.Subscribe(newValue => 
    Console.WriteLine($"Message changed: {newValue}"));

// Update the value (triggers subscribers)
message.Value = "Hello BlazorSignalStore!";

// Clean up
subscription.Dispose();
```

### Computed Signals

Computed signals derive their value from other signals and automatically update:

```csharp
var firstName = new Signal<string>("John");
var lastName = new Signal<string>("Doe");

var fullName = new Computed<string>(() => 
    $"{firstName.Value} {lastName.Value}", firstName, lastName);

Console.WriteLine(fullName.Value); // "John Doe"

firstName.Value = "Jane";
Console.WriteLine(fullName.Value); // "Jane Doe" (automatically updated)
```

### Blazor Integration

Use the `useSignal` extension method for automatic component re-rendering:

```razor
@inherits SignalComponentBase
@using BlazorSignalStore.Core
@inject MyStore Store

@code {
    private Func<bool>? isLoading;
    private Func<List<string>>? items;
    
    protected override void OnInitialized()
    {
        isLoading = this.useSignal(Store.IsLoading);
        items = this.useSignal(Store.Items);
    }
    
    private async Task LoadItems()
    {
        Store.IsLoading.Value = true;
        try
        {
            // Simulate API call
            await Task.Delay(1000);
            Store.Items.Value = new List<string> { "Item 1", "Item 2", "Item 3" };
        }
        finally
        {
            Store.IsLoading.Value = false;
        }
    }
}
```

## Advanced Examples

### State Management

Create a comprehensive state management solution:

```csharp
// AppState.cs
using BlazorSignalStore.Core;

public class AppState : StoreBase
{
    public Signal<User?> CurrentUser { get; } = new(null);
    public Signal<bool> IsLoading { get; } = new(false);
    public Signal<List<Notification>> Notifications { get; } = new(new());
    
    public Computed<bool> IsAuthenticated { get; }
    public Computed<int> UnreadCount { get; }
    
    public AppState()
    {
        IsAuthenticated = new Computed<bool>(() => CurrentUser.Value != null, CurrentUser);
        UnreadCount = new Computed<int>(() => 
            Notifications.Value.Count(n => !n.IsRead), Notifications);
    }
}
```

Register as a store:

```csharp
// Program.cs
builder.Services.AddSignalStore<AppState>();
```

Use in components:

```razor
@inherits SignalComponentBase
@using BlazorSignalStore.Core
@inject AppState State

@if (isAuthenticated())
{
    <p>Welcome, @currentUser()?.Name!</p>
    
    @if (unreadCount() > 0)
    {
        <div class="alert alert-info">
            You have @unreadCount() unread notifications
        </div>
    }
}
else
{
    <p>Please log in</p>
}

@code {
    private Func<bool>? isAuthenticated;
    private Func<User?>? currentUser;
    private Func<int>? unreadCount;
    
    protected override void OnInitialized()
    {
        isAuthenticated = this.useSignal(State.IsAuthenticated);
        currentUser = this.useSignal(State.CurrentUser);
        unreadCount = this.useSignal(State.UnreadCount);
    }
}
```

### Shopping Cart Example

```csharp
// ShoppingCartStore.cs
using BlazorSignalStore.Core;

public class ShoppingCartStore : StoreBase
{
    public Signal<List<Product>> Products { get; } = new(new List<Product>
    {
        new("Laptop", 999.99m),
        new("Mouse", 29.99m),
        new("Keyboard", 79.99m)
    });
    
    public Signal<List<Product>> CartItems { get; } = new(new());
    public Computed<decimal> CartTotal { get; }
    
    public ShoppingCartStore()
    {
        CartTotal = new Computed<decimal>(() => 
            CartItems.Value.Sum(p => p.Price), CartItems);
    }
    
    public void AddToCart(Product product)
    {
        var currentItems = new List<Product>(CartItems.Value) { product };
        CartItems.Value = currentItems;
    }
}

public record Product(string Name, decimal Price);
```

```razor
@inherits SignalComponentBase
@using BlazorSignalStore.Core
@inject ShoppingCartStore Store

<h3>Shopping Cart</h3>

<div class="row">
    <div class="col-md-8">
        <h4>Products</h4>
        @foreach (var product in products())
        {
            <div class="card mb-2">
                <div class="card-body">
                    <h5>@product.Name - $@product.Price</h5>
                    <button class="btn btn-primary" 
                            @onclick="() => Store.AddToCart(product)">
                        Add to Cart
                    </button>
                </div>
            </div>
        }
    </div>
    
    <div class="col-md-4">
        <h4>Cart (@cartItems().Count items)</h4>
        <p><strong>Total: $@cartTotal()</strong></p>
        
        @foreach (var item in cartItems())
        {
            <div class="d-flex justify-content-between">
                <span>@item.Name</span>
                <span>$@item.Price</span>
            </div>
        }
    </div>
</div>

@code {
    private Func<List<Product>>? products;
    private Func<List<Product>>? cartItems;
    private Func<decimal>? cartTotal;
    
    protected override void OnInitialized()
    {
        products = this.useSignal(Store.Products);
        cartItems = this.useSignal(Store.CartItems);
        cartTotal = this.useSignal(Store.CartTotal);
    }
}
```

## Performance Tips

### 1. Use Computed for Derived Values

Instead of recalculating values in the UI, use computed signals in your store:

```csharp
// ❌ Don't do this in the component
<p>Total: @Store.Items.Value.Sum(x => x.Price)</p>

// ✅ Do this - create computed in store
public class MyStore : StoreBase 
{
    public Signal<List<Item>> Items { get; } = new(new());
    public Computed<decimal> TotalPrice { get; }
    
    public MyStore()
    {
        TotalPrice = new Computed<decimal>(() => 
            Items.Value.Sum(x => x.Price), Items);
    }
}

// Then use in component (which needs @inherits SignalComponentBase)
<p>Total: @totalPrice()</p>

@code {
    private Func<decimal>? totalPrice;
    
    protected override void OnInitialized()
    {
        totalPrice = this.useSignal(Store.TotalPrice);
    }
}
```

### 2. Batch Updates

For multiple related updates, use a single state object in your store:

```csharp
// ❌ These will trigger separate re-renders
Store.UserName.Value = name;
Store.UserEmail.Value = email;

// ✅ Better: Use a single signal with a record/object
public class UserStore : StoreBase
{
    public Signal<UserProfile> Profile { get; } = new(new("", ""));
    
    public void UpdateProfile(string name, string email)
    {
        Profile.Value = Profile.Value with { Name = name, Email = email };
    }
}

public record UserProfile(string Name, string Email);
```

### 3. Memory Management

Components that inherit `SignalComponentBase` release their `useSignal` subscriptions when disposed. If you manually subscribe to signals, always dispose:

```csharp
public class MyService : IDisposable
{
    private readonly List<IDisposable> _subscriptions = new();
    
    public MyService(MyStore store)
    {
        _subscriptions.Add(store.SomeSignal.Subscribe(HandleChange));
    }
    
    public void Dispose()
    {
        foreach (var sub in _subscriptions)
            sub.Dispose();
    }
    
    private void HandleChange(string data) { }
}
```

## Next Steps

- Explore the [API Reference](api-reference.md) for detailed documentation
- Check out the [samples](../samples/) for more complex examples
- Learn about advanced patterns and best practices
- Contribute to the project on [GitHub](https://github.com/TempooDev/BlazorSignalStore)

# API Reference

Namespaces: `BlazorSignalStore` (registration) and `BlazorSignalStore.Core` (everything else).

## Signal&lt;T&gt;

| Member | Description |
|--------|-------------|
| `Signal(T initialValue)` | Creates a signal. |
| `T Value { get; set; }` | Setting a value that is not `Equals` to the current one notifies subscribers. |
| `T Invoke()` | Returns `Value`. |
| `IDisposable Subscribe(Action<T> listener)` | Calls `listener` with the current value and on every change. Dispose to stop. |
| `event Action<T>? Changed` | Raised on every change. |
| implicit `T` | A signal can be used where its value is expected. |

## Computed&lt;T&gt; : Signal&lt;T&gt;, IDisposable

`Computed(Func<T> computeFn, params object[] dependencies)`

Recalculates when any dependency changes. Dependencies must be `Signal<T>` or `Computed<T>` instances and are
**not** detected automatically: a computed with none never updates. Anything else throws `ArgumentException`.
Treat `Value` as read-only. `Dispose()` detaches it from its dependencies.

## useSignal (extensions on `ComponentBase`)

| Method | Description |
|--------|-------------|
| `SignalValue<T> useSignal(Signal<T>)` / `(Computed<T>)` | Re-renders the component on change. |
| `Func<T> useSignal(signal, bool useAsFunction)` | Same, typed as a function. |

`SignalValue<T>` exposes `Value`, `Invoke()`, converts to `T` and `Func<T>`, and is `IDisposable`.
Call `useSignal` once, in `OnInitialized`.

## SignalComponentBase : ComponentBase, IDisposable

Base component that disposes every `useSignal` subscription with the component. Use
`@inherits SignalComponentBase`; overrides of `Dispose()` must call `base.Dispose()`.

## StoreBase

Empty abstract base class to mark stores.

## ServiceCollectionExtensions

`IServiceCollection AddSignalStore<TStore>(this IServiceCollection services) where TStore : class`

Registers `TStore` as scoped.

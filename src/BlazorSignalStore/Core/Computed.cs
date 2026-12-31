using System;

namespace BlazorSignalStore.Core
{
    /// <summary>
    /// Derived signal: automatically recalculates when its dependencies change.
    /// </summary>
    public class Computed<T> : Signal<T>, IDisposable
    {
        private readonly Func<T> _computeFn;
        private readonly IDisposable[] _subscriptions;

        /// <summary>
        /// Creates a computed signal that recalculates its value when any of its dependencies change.
        /// </summary>
        /// <param name="computeFn">The function used to compute the value.</param>
        /// <param name="dependencies">The dependencies that trigger recalculation.</param>
        public Computed(Func<T> computeFn, params object[] dependencies) : base(default!)
        {
            _computeFn = computeFn;

            _subscriptions = dependencies
                .Select(dep => dep as ISignal ?? throw new ArgumentException(
                    $"Computed dependency of type '{dep?.GetType().Name ?? "null"}' is not a Signal<T> or Computed<T>.",
                    nameof(dependencies)))
                .ToList() // validate every dependency before subscribing to any
                .Select(signal => signal.OnChange(OnDependencyChanged))
                .ToArray();

            // Calculate initial value
            Value = _computeFn();
        }

        /// <summary>
        /// Handles dependency change events by recalculating the value.
        /// </summary>
        private void OnDependencyChanged()
        {
            Value = _computeFn();
        }

        /// <summary>
        /// Disposes all subscriptions when the computed signal is disposed.
        /// </summary>
        public void Dispose()
        {
            foreach (var subscription in _subscriptions)
            {
                subscription?.Dispose();
            }
        }
    }
}

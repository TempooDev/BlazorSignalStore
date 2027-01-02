using Microsoft.AspNetCore.Components;

namespace BlazorSignalStore.Core
{
    /// <summary>
    /// Base component that releases every <c>useSignal</c> subscription when the component is disposed.
    /// Use it with <c>@inherits SignalComponentBase</c>.
    /// </summary>
    public abstract class SignalComponentBase : ComponentBase, IDisposable
    {
        private readonly List<IDisposable> _subscriptions = new();

        internal void Track(IDisposable subscription) => _subscriptions.Add(subscription);

        /// <summary>
        /// Releases the signal subscriptions. Overrides must call the base method.
        /// </summary>
        public virtual void Dispose()
        {
            _subscriptions.ForEach(s => s.Dispose());
            _subscriptions.Clear();
            GC.SuppressFinalize(this);
        }
    }
}

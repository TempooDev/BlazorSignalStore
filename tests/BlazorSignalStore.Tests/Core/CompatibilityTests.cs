using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Rendering;
using BlazorSignalStore.Core;

namespace BlazorSignalStore.Tests.Core;

public class CompatibilityTests : TestContext
{
    [Fact]
    public void Computed_WithNonSignalDependency_ShouldThrowClearError()
    {
        Action act = () => _ = new Computed<int>(() => 1, "not a signal");

        act.Should().Throw<ArgumentException>().WithMessage("*String*not a Signal*");
    }

    [Fact]
    public void Computed_WithNullDependency_ShouldThrowClearError()
    {
        Action act = () => _ = new Computed<int>(() => 1, new object[] { null! });

        act.Should().Throw<ArgumentException>().WithMessage("*null*not a Signal*");
    }

    [Fact]
    public void Computed_WithCustomTypeDependency_ShouldRecompute()
    {
        var items = new Signal<List<int>>(new());
        var count = new Computed<int>(() => items.Value.Count, items);

        items.Value = new() { 1, 2 };

        count.Value.Should().Be(2);
    }

    [Fact]
    public async Task UseSignal_ChangeFromBackgroundThread_ShouldRerender()
    {
        var signal = new Signal<int>(0);
        var component = RenderComponent<TrackedComponent>(p => p.Add(c => c.Source, signal));

        await Task.Run(() => signal.Value = 7);

        component.WaitForAssertion(() => component.Markup.Should().Be("7"));
    }

    [Fact]
    public void SignalComponentBase_WhenDisposed_ShouldUnsubscribe()
    {
        var signal = new Signal<int>(0);
        RenderComponent<TrackedComponent>(p => p.Add(c => c.Source, signal));
        signal.SubscriberCount().Should().Be(1);

        DisposeComponents();

        signal.SubscriberCount().Should().Be(0);
    }
}

internal static class SignalTestExtensions
{
    public static int SubscriberCount<T>(this Signal<T> signal)
    {
        var field = typeof(Signal<T>).GetField("Changed",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        return ((Delegate?)field.GetValue(signal))?.GetInvocationList().Length ?? 0;
    }
}

public class TrackedComponent : SignalComponentBase
{
    private Func<int> _value = default!;

    [Microsoft.AspNetCore.Components.Parameter] public Signal<int> Source { get; set; } = default!;

    protected override void OnInitialized() => _value = this.useSignal(Source);

    protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, _value());
}

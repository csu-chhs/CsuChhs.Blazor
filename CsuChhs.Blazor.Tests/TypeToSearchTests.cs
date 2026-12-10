using Bunit;
using CsuChhs.Blazor.Components.Forms;
using Microsoft.AspNetCore.Components;

namespace CsuChhs.Blazor.Tests;

public class TypeToSearchTests : BunitContext
{
    [Fact]
    public void Renders_InputWithPlaceholder()
    {
        var cut = Render<TypeToSearch>();

        Assert.Equal("Search...", cut.Find("input").GetAttribute("placeholder"));
    }

    [Fact]
    public async Task Typing_InvokesCallback_AfterDebounce()
    {
        var tcs = new TaskCompletionSource<string>();
        var cut = Render<TypeToSearch>(p => p
            .Add(c => c.Debounce, 20)
            .Add(c => c.SearchQueryChanged, EventCallback.Factory.Create<string>(this, s => tcs.TrySetResult(s))));

        cut.Find("input").Input("hello");

        var winner = await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(5)));
        Assert.Same(tcs.Task, winner);
        Assert.Equal("hello", await tcs.Task);
    }

    [Fact]
    public void ExtraAttributes_AreForwardedToInput()
    {
        var cut = Render<TypeToSearch>(p => p.AddUnmatched("data-x", "1"));

        Assert.Equal("1", cut.Find("input").GetAttribute("data-x"));
    }
}

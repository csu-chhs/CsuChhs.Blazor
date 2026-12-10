using Bunit;
using CsuChhs.Blazor.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CsuChhs.Blazor.Tests;

public class TypeaheadTests : BunitContext
{
    private string? _selected;

    private static Task<IEnumerable<string>> Search(string q)
        => Task.FromResult<IEnumerable<string>>(new[] { "alpha", "beta" });

    private IRenderedComponent<Typeahead<string, string>> RenderTypeahead(
        Action<ComponentParameterCollectionBuilder<Typeahead<string, string>>>? extra = null)
        => Render<Typeahead<string, string>>(p =>
        {
            p.Add(c => c.SearchMethod, Search)
             .Add(c => c.Value, _selected)
             .Add(c => c.ValueChanged, EventCallback.Factory.Create<string>(this, v => _selected = v))
             .Add(c => c.ValueExpression, () => _selected!);
            extra?.Invoke(p);
        });

    public TypeaheadTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    [Fact]
    public void WithoutSearchMethod_Throws()
    {
        Assert.ThrowsAny<Exception>(() => Render<Typeahead<string, string>>(p => p
            .Add(c => c.ValueExpression, () => _selected!)));
    }

    [Fact]
    public void WithoutValueExpression_Throws_ClearMessage()
    {
        var ex = Assert.ThrowsAny<Exception>(() => Render<Typeahead<string, string>>(p => p
            .Add(c => c.SearchMethod, Search)));

        Assert.Contains("ValueExpression", ex.ToString());
    }

    [Fact]
    public void Renders_Placeholder_WhenNoValue()
    {
        var cut = RenderTypeahead(p => p.Add(c => c.Placeholder, "Pick one"));

        Assert.Equal("Pick one", cut.Find(".typeahead-value-placeholder").TextContent);
    }

    [Fact]
    public void Renders_NoPlaceholderText_WhenPlaceholderNull()
    {
        var cut = RenderTypeahead();

        Assert.Equal(string.Empty, cut.Find(".typeahead-value-placeholder").TextContent);
    }

    [Fact]
    public async Task Focus_OpensSearchMode_AndCallsJs()
    {
        var cut = RenderTypeahead();

        await cut.InvokeAsync(() => cut.Instance.HandleFocus());

        Assert.True(cut.Instance.SearchMode);
        JSInterop.VerifyInvoke("BlazorControls.setFocus");
        JSInterop.VerifyInvoke("BlazorControls.preventEnter");
    }

    [Fact]
    public async Task Focus_WhenJsCircuitDisconnected_DoesNotThrow()
    {
        JSInterop.Mode = JSRuntimeMode.Strict;
        JSInterop.SetupVoid("BlazorControls.setFocus", _ => true)
            .SetException(new JSDisconnectedException("gone"));
        JSInterop.SetupVoid("BlazorControls.preventEnter", _ => true)
            .SetException(new JSDisconnectedException("gone"));
        var cut = RenderTypeahead();

        await cut.InvokeAsync(() => cut.Instance.HandleFocus());

        Assert.True(cut.Instance.SearchMode);
    }

    [Fact]
    public async Task Blur_ClosesSearchMode()
    {
        var cut = RenderTypeahead();
        await cut.InvokeAsync(() => cut.Instance.HandleFocus());

        await cut.InvokeAsync(() => cut.Instance.HandleBlur());

        Assert.False(cut.Instance.SearchMode);
    }

    [Fact]
    public async Task SelectResult_RaisesValueChanged_AndClosesSearch()
    {
        var cut = RenderTypeahead();
        await cut.InvokeAsync(() => cut.Instance.HandleFocus());

        await cut.InvokeAsync(() => cut.Instance.SelectResult("beta"));

        Assert.Equal("beta", _selected);
        Assert.False(cut.Instance.SearchMode);
    }

    [Fact]
    public async Task Clear_RaisesValueChangedWithNull()
    {
        _selected = "alpha";
        var cut = RenderTypeahead();

        await cut.InvokeAsync(() => cut.Instance.Clear());

        Assert.Null(_selected);
    }

    [Fact]
    public async Task Search_PopulatesResults()
    {
        var cut = RenderTypeahead();

        await cut.InvokeAsync(() => cut.Instance.Search(null, null!));

        Assert.Equal(new[] { "alpha", "beta" }, cut.Instance.SearchResults);
        Assert.False(cut.Instance.Loading);
    }

    [Fact]
    public void SelectedValue_IsRendered_AndClearButtonShown()
    {
        _selected = "alpha";

        var cut = RenderTypeahead();

        Assert.Equal("alpha", cut.Find(".typeahead-single-value").TextContent.Trim());
        Assert.NotNull(cut.Find(".typeahead-clear-indicator"));
    }

    [Fact]
    public void Multiselect_RendersEachValue()
    {
        var values = new List<string> { "a", "b" };

        var cut = Render<Typeahead<string, string>>(p => p
            .Add(c => c.SearchMethod, Search)
            .Add(c => c.Values, values)
            .Add(c => c.ValuesExpression, () => values));

        Assert.Equal(2, cut.FindAll(".typeahead-multi-value").Count);
    }

    [Fact]
    public async Task Multiselect_SelectResult_TogglesValue()
    {
        IList<string>? received = null;
        var values = new List<string> { "a" };
        var cut = Render<Typeahead<string, string>>(p => p
            .Add(c => c.SearchMethod, Search)
            .Add(c => c.Values, values)
            .Add(c => c.ValuesChanged, EventCallback.Factory.Create<IList<string>>(this, v => received = v))
            .Add(c => c.ValuesExpression, () => values));

        await cut.InvokeAsync(() => cut.Instance.SelectResult("b"));

        Assert.Equal(new[] { "a", "b" }, received);
    }
}

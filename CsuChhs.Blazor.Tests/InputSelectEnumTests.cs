using System.ComponentModel.DataAnnotations;
using Bunit;
using CsuChhs.Blazor.Components.Forms;
using Microsoft.AspNetCore.Components;

namespace CsuChhs.Blazor.Tests;

public enum Fruit
{
    Cherry,
    [Display(Name = "Apple Pie")] Apple,
    Banana
}

public class InputSelectEnumTests : BunitContext
{
    private sealed class Model
    {
        public Fruit Required { get; set; }
        public Fruit? Optional { get; set; }
    }

    [Fact]
    public void Renders_DefaultOption_And_OptionsOrderedByDisplayName()
    {
        var model = new Model();

        var cut = Render<InputSelectEnum<Fruit>>(p => p
            .Add(c => c.Value, model.Required)
            .Add(c => c.ValueExpression, () => model.Required));

        var options = cut.FindAll("option");
        Assert.Equal(new[] { "Choose an option", "Apple Pie", "Banana", "Cherry" },
            options.Select(o => o.TextContent).ToArray());
        Assert.Equal("null", options[0].GetAttribute("value"));
        // The value comes from the enum member name, the text from the Display attribute.
        Assert.Equal("Apple", options[1].GetAttribute("value"));
    }

    [Fact]
    public void Selecting_Option_Updates_Value()
    {
        var model = new Model();
        Fruit? received = null;

        var cut = Render<InputSelectEnum<Fruit>>(p => p
            .Add(c => c.Value, model.Required)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<Fruit>(this, v => received = v))
            .Add(c => c.ValueExpression, () => model.Required));

        cut.Find("select").Change("Banana");

        Assert.Equal(Fruit.Banana, received);
    }

    [Fact]
    public void NullableEnum_ChoosingNullOption_YieldsNull()
    {
        var model = new Model { Optional = Fruit.Apple };
        var changed = false;
        Fruit? received = Fruit.Apple;

        var cut = Render<InputSelectEnum<Fruit?>>(p => p
            .Add(c => c.Value, model.Optional)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<Fruit?>(this, v =>
            {
                changed = true;
                received = v;
            }))
            .Add(c => c.ValueExpression, () => model.Optional));

        cut.Find("select").Change("null");

        Assert.True(changed);
        Assert.Null(received);
    }

    [Fact]
    public void NonNullableEnum_ChoosingNullOption_IsInvalid()
    {
        var model = new Model();
        var changed = false;

        var cut = Render<InputSelectEnum<Fruit>>(p => p
            .Add(c => c.Value, model.Required)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<Fruit>(this, _ => changed = true))
            .Add(c => c.ValueExpression, () => model.Required));

        cut.Find("select").Change("null");

        Assert.False(changed);
    }
}

public class InputSelectEnumOptionGroupTests : BunitContext
{
    private sealed class Model
    {
        public Fruit Value { get; set; }
    }

    private IRenderedComponent<InputSelectEnumOptionGroup<Fruit>> RenderWith(
        Dictionary<string, object>? attributes)
    {
        var model = new Model();
        return Render<InputSelectEnumOptionGroup<Fruit>>(p =>
        {
            p.Add(c => c.Value, model.Value)
             .Add(c => c.ValueExpression, () => model.Value);
            if (attributes != null)
                p.Add(c => c.AdditionalAttributes, attributes);
        });
    }

    [Fact]
    public void WithoutOptionGroups_RendersFlatOptionsInEnumOrder()
    {
        var cut = RenderWith(null);

        Assert.Empty(cut.FindAll("optgroup"));
        Assert.Equal(new[] { "Choose an option", "Cherry", "Apple Pie", "Banana" },
            cut.FindAll("option").Select(o => o.TextContent).ToArray());
    }

    [Fact]
    public void WithOptionGroups_WrapsOptionsInOptgroup()
    {
        var cut = RenderWith(new Dictionary<string, object>
        {
            ["optionGroups"] = new List<OptionGroup> { new(0, 1, "First") }
        });

        var group = Assert.Single(cut.FindAll("optgroup"));
        Assert.Equal("First", group.GetAttribute("label"));
        Assert.Equal(2, group.QuerySelectorAll("option").Length);
    }

    [Fact]
    public void NonOptionGroupAttributeValue_IsIgnored()
    {
        var cut = RenderWith(new Dictionary<string, object> { ["optionGroups"] = "not a list" });

        Assert.Empty(cut.FindAll("optgroup"));
    }
}

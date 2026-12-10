using Bunit;
using CsuChhs.Blazor.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CsuChhs.Blazor.Tests;

public class DateTimePickerTests : BunitContext
{
    private DateTime? _date;
    private DateTime _requiredDate;
    private TimeSpan? _time;

    public DateTimePickerTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private IRenderedComponent<DateTimePicker<DateTime?>> RenderNullableDate(
        Action<ComponentParameterCollectionBuilder<DateTimePicker<DateTime?>>>? extra = null)
        => Render<DateTimePicker<DateTime?>>(p =>
        {
            p.Add(c => c.Value, _date)
             .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, v => _date = v))
             .Add(c => c.ValueExpression, () => _date);
            extra?.Invoke(p);
        });

    [Fact]
    public void WithoutValueExpression_Throws_ClearMessage()
    {
        var ex = Assert.ThrowsAny<Exception>(() => Render<DateTimePicker<DateTime?>>());

        Assert.Contains("ValueExpression", ex.ToString());
    }

    [Fact]
    public void NullValue_RendersEmptyInput()
    {
        var cut = RenderNullableDate();

        Assert.Equal(string.Empty, cut.Find("input").GetAttribute("value") ?? string.Empty);
    }

    [Fact]
    public void Value_IsFormattedInInput()
    {
        _date = new DateTime(2024, 3, 7);

        var cut = RenderNullableDate();

        Assert.Equal("3/7/2024", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void TypingValidDate_UpdatesValue()
    {
        var cut = RenderNullableDate();

        cut.Find("input").Change("12/25/2023");

        Assert.Equal(new DateTime(2023, 12, 25), _date);
    }

    [Fact]
    public void ClearingInput_OnNullableType_SetsNull()
    {
        _date = new DateTime(2024, 3, 7);
        var cut = RenderNullableDate();

        cut.Find("input").Change("");

        Assert.Null(_date);
    }

    [Fact]
    public void TypingGarbage_DoesNotChangeValue()
    {
        _date = new DateTime(2024, 3, 7);
        var cut = RenderNullableDate();

        cut.Find("input").Change("not a date");

        Assert.Equal(new DateTime(2024, 3, 7), _date);
    }

    [Fact]
    public void ClearButton_SetsNull()
    {
        _date = new DateTime(2024, 3, 7);
        var cut = RenderNullableDate();

        cut.Find("button.datetimepicker-clear-button").Click();

        Assert.Null(_date);
    }

    [Fact]
    public void NonNullableDateTime_Renders()
    {
        _requiredDate = new DateTime(2020, 1, 2);

        var cut = Render<DateTimePicker<DateTime>>(p => p
            .Add(c => c.Value, _requiredDate)
            .Add(c => c.ValueExpression, () => _requiredDate));

        Assert.Equal("1/2/2020", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void TimeMode_ParsesTimeSpan()
    {
        var cut = Render<DateTimePicker<TimeSpan?>>(p => p
            .Add(c => c.Mode, DateTimePickerMode.Time)
            .Add(c => c.Value, _time)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<TimeSpan?>(this, v => _time = v))
            .Add(c => c.ValueExpression, () => _time));

        cut.Find("input").Change("1:30 PM");

        Assert.Equal(new TimeSpan(13, 30, 0), _time);
    }

    [Fact]
    public void FirstRender_CallsPreventEnterInterop()
    {
        RenderNullableDate();

        JSInterop.VerifyInvoke("BlazorControls.preventEnter");
    }

    [Fact]
    public void FirstRender_WhenCircuitDisconnected_DoesNotThrow()
    {
        JSInterop.Mode = JSRuntimeMode.Strict;
        JSInterop.SetupVoid("BlazorControls.preventEnter", _ => true)
            .SetException(new JSDisconnectedException("gone"));

        var cut = RenderNullableDate();

        Assert.NotNull(cut.Find("input"));
    }

    [Fact]
    public void ExtraCssClass_IsAppliedToInput()
    {
        var cut = RenderNullableDate(p => p.AddUnmatched("class", "my-class"));

        Assert.Contains("my-class", cut.Find("input").ClassName);
    }
}

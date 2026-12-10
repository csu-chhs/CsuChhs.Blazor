using CsuChhs.Blazor.Components.Forms;

namespace CsuChhs.Blazor.Tests;

public class InputSelectNumberTests
{
    // Exposes the protected parser so it can be tested without rendering.
    private sealed class Testable<T> : InputSelectNumber<T>
    {
        public (bool Success, T? Result, string? Error) Parse(string? value)
        {
            var ok = TryParseValueFromString(value, out var result, out var error);
            return (ok, result, error);
        }
    }

    [Theory]
    [InlineData("42", 42)]
    [InlineData("-7", -7)]
    public void Int_ParsesValidNumber(string input, int expected)
    {
        var (ok, result, error) = new Testable<int>().Parse(input);

        Assert.True(ok);
        Assert.Equal(expected, result);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    public void Int_InvalidValue_FailsWithMessage(string? input)
    {
        var (ok, result, error) = new Testable<int>().Parse(input);

        Assert.False(ok);
        Assert.Equal(0, result);
        Assert.Equal("The chosen value is not a valid number.", error);
    }

    [Fact]
    public void NullableInt_ParsesValidNumber()
    {
        var (ok, result, error) = new Testable<int?>().Parse("5");

        Assert.True(ok);
        Assert.Equal(5, result);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData(null)]
    public void NullableInt_InvalidValue_IsSuccessfulNull(string? input)
    {
        var (ok, result, error) = new Testable<int?>().Parse(input);

        Assert.True(ok);
        Assert.Null(result);
        Assert.Null(error);
    }

    [Fact]
    public void Long_Double_Float_Decimal_ParseValidNumbers()
    {
        Assert.Equal(9_000_000_000L, new Testable<long>().Parse("9000000000").Result);
        Assert.Equal(1.5d, new Testable<double>().Parse("1.5").Result);
        Assert.Equal(2.5f, new Testable<float>().Parse("2.5").Result);
        Assert.Equal(3.25m, new Testable<decimal>().Parse("3.25").Result);
    }

    [Fact]
    public void NullableLongDoubleFloatDecimal_InvalidValue_ReturnNull()
    {
        Assert.Null(new Testable<long?>().Parse("x").Result);
        Assert.Null(new Testable<double?>().Parse("x").Result);
        Assert.Null(new Testable<float?>().Parse("x").Result);
        Assert.Null(new Testable<decimal?>().Parse("x").Result);
        Assert.True(new Testable<decimal?>().Parse("x").Success);
    }

    [Fact]
    public void NonNullableTypes_InvalidValue_Fail()
    {
        Assert.False(new Testable<long>().Parse("x").Success);
        Assert.False(new Testable<double>().Parse("x").Success);
        Assert.False(new Testable<float>().Parse("x").Success);
        Assert.False(new Testable<decimal>().Parse("x").Success);
    }

    [Fact]
    public void UnsupportedType_FallsBackToBaseImplementation()
    {
        // InputSelect<T> base handles strings.
        var (ok, result, _) = new Testable<string>().Parse("hello");

        Assert.True(ok);
        Assert.Equal("hello", result);
    }
}

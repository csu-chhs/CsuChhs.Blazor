using System.Security.Claims;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using CsuChhs.Blazor.Components.Auth;
using CsuChhs.Blazor.Components.Common;
using CsuChhs.Blazor.Components.Errors;
using CsuChhs.Blazor.Components.Spinner;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Routing;

namespace CsuChhs.Blazor.Tests;

public class GetImageTests : BunitContext
{
    [Fact]
    public void RendersImageUrl_WithoutClassName()
    {
        var cut = Render<GetImage>(p => p
            .Add(c => c.Id, 12)
            .Add(c => c.ImageServicePath, "images/")
            .Add(c => c.Alt, "photo"));

        var img = cut.Find("img");
        Assert.Contains("images/12?r=", img.GetAttribute("src"));
        Assert.Equal("photo", img.GetAttribute("alt"));
        Assert.Null(img.GetAttribute("class"));
    }

    [Fact]
    public void RendersClassName_WhenProvided()
    {
        var cut = Render<GetImage>(p => p
            .Add(c => c.Id, 1)
            .Add(c => c.ImageServicePath, "i/")
            .Add(c => c.ClassName, "rounded"));

        Assert.Equal("rounded", cut.Find("img").GetAttribute("class"));
    }
}

public class RedirectToLoginTests : BunitContext
{
    private static Task<AuthenticationState> State(ClaimsPrincipal principal)
        => Task.FromResult(new AuthenticationState(principal));

    [Fact]
    public void WithoutCascadingAuthState_RedirectsToLogin_InsteadOfThrowing()
    {
        var nav = Services.GetRequiredService<NavigationManager>();

        var cut = Render<RedirectToLogin>();

        Assert.Contains("auth/login", nav.Uri);
        Assert.Empty(cut.FindAll(".alert"));
    }

    [Fact]
    public void Unauthenticated_RedirectsToLogin()
    {
        var nav = Services.GetRequiredService<NavigationManager>();

        Render<RedirectToLogin>(p => p.AddCascadingValue(State(new ClaimsPrincipal(new ClaimsIdentity()))));

        Assert.Contains("auth/login", nav.Uri);
    }

    [Fact]
    public void Authenticated_ShowsPermissionDenied()
    {
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "bob") }, "test");

        var cut = Render<RedirectToLogin>(p => p.AddCascadingValue(State(new ClaimsPrincipal(identity))));

        Assert.Contains("Permission Denied", cut.Markup);
    }
}

public class RedirectToLocalLoginTests : BunitContext
{
    [Fact]
    public void AfterRender_NavigatesToLocalLogin()
    {
        var nav = Services.GetRequiredService<NavigationManager>();

        Render<RedirectToLocalLogin>();

        Assert.EndsWith("Identity/Account/Login", nav.Uri);
    }
}

public class ErrorHandlerTests : BunitContext
{
    [Fact]
    public void RendersWithoutChildContent()
    {
        var cut = Render<CHHSGlobalErrorHandler>();

        Assert.Equal(string.Empty, cut.Markup.Trim());
    }

    [Fact]
    public void RendersChildContent()
    {
        var cut = Render<CHHSGlobalErrorHandler>(p => p.AddChildContent("<span>child</span>"));

        Assert.Contains("<span>child</span>", cut.Markup);
    }

    [Fact]
    public void ProcessException_UnknownException_NavigatesToFatal()
    {
        var nav = Services.GetRequiredService<NavigationManager>();
        var cut = Render<CHHSGlobalErrorHandler>();

        cut.Instance.ProcessException(new InvalidOperationException());

        Assert.EndsWith("error/fatal", nav.Uri);
    }
}

public class SpinnerTests : BunitContext
{
    [Fact]
    public void Circle_RendersContainerWithBaseClass_AndDots()
    {
        var cut = Render<Circle>();

        var div = cut.Find("div.sk-circle");
        Assert.Equal(12, div.QuerySelectorAll(".sk-circle-dot").Length);
        Assert.DoesNotContain("sk-center", div.ClassName);
    }

    [Fact]
    public void Circle_AppliesCenterColorAndSize()
    {
        var cut = Render<Circle>(p => p
            .Add(c => c.Center, true)
            .Add(c => c.Color, "red")
            .Add(c => c.Size, "40px"));

        var div = cut.Find("div.sk-circle");
        Assert.Contains("sk-center", div.ClassName);
        var style = div.GetAttribute("style");
        Assert.Contains("--sk-color:red", style!.Replace(" ", ""));
        Assert.Contains("--sk-size:40px", style.Replace(" ", ""));
    }

    [Fact]
    public void SpinnerContainer_WithoutBaseCssOrChildContent_Renders()
    {
        var cut = Render<SpinnerContainer>();

        Assert.NotNull(cut.Find("div"));
    }
}

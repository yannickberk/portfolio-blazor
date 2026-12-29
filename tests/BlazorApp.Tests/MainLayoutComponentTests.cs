using Bunit;
using BlazorApp.Shared;
using Microsoft.AspNetCore.Components;

namespace BlazorApp.Tests;

/// <summary>
/// Tests for MainLayout component to ensure proper rendering.
/// </summary>
public class MainLayoutComponentTests : BunitContext
{
    [Fact]
    [Trait("Category", "UI")]
    public void Render_Always_RendersMainDiv()
    {
        // Act
        var cut = Render<MainLayout>();

        // Assert
        Assert.Contains("id=\"main\"", cut.Markup);
    }

    [Fact]
    [Trait("Category", "UI")]
    public void Render_WithBody_RendersBodyContent()
    {
        // Arrange
        var bodyContent = "Test Body Content";

        // Act
        var cut = Render<MainLayout>(parameters => parameters
            .Add(p => p.Body, (RenderFragment)(builder =>
            {
                builder.AddContent(0, bodyContent);
            })));

        // Assert
        Assert.Contains(bodyContent, cut.Markup);
    }

    [Fact]
    [Trait("Category", "UI")]
    public void Render_Always_HasCorrectStructure()
    {
        // Act
        var cut = Render<MainLayout>();

        // Assert
        var mainDiv = cut.Find("#main");
        Assert.NotNull(mainDiv);
    }
}

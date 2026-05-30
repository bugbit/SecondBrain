using SecondBrain.Application.Services;
using SecondBrain.Application.Models;
using Xunit;

namespace SecondBrain.Application.Tests;

public sealed class MarkdownServicesTests
{
    private readonly MarkdownServices _markdownServices = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ExtractTextBlocks_WhenMarkdownIsNullOrWhitespace_ReturnsEmpty(string? markdown)
    {
        var result = _markdownServices.ExtractTextBlocks(markdown);

        Assert.Empty(result);
    }

    [Fact]
    public void ExtractTextBlocks_WhenMarkdownContainsLinksImagesAndAutolinks_ReturnsExpectedBlocks()
    {
        var markdown = """
            Texto con [enlace](https://example.com 'Sitio') y una ![imagen](https://example.com/img.png 'Miniatura').

            Autolink: <https://contoso.com>.
            """;

        var result = _markdownServices.ExtractTextBlocks(markdown).ToArray();

        Assert.Equal(3, result.Length);

        AssertBlock(result[0], "https://example.com", "enlace", false);
        AssertBlock(result[1], "https://example.com/img.png", "imagen", true);
        AssertBlock(result[2], "https://contoso.com", "https://contoso.com", false);
    }

    [Fact]
    public void ExtractTextBlocks_WhenMarkdownContainsMultipleLinks_ReturnsAllBlocksInOrder()
    {
        var markdown = """
            [uno](https://one.example)
            texto intermedio
            ![dos](https://two.example/image.png)
            <https://three.example>
            """;

        var result = _markdownServices.ExtractTextBlocks(markdown).ToArray();

        Assert.Equal(3, result.Length);
        AssertBlock(result[0], "https://one.example", "uno", false);
        AssertBlock(result[1], "https://two.example/image.png", "dos", true);
        AssertBlock(result[2], "https://three.example", "https://three.example", false);
    }

    [Fact]
    public void ExtractTextBlocks_WhenMarkdownHasNoUrls_ReturnsEmpty()
    {
        var markdown = """
            Este texto no tiene enlaces.
            Solo párrafos, listas y formato.
            """;

        var result = _markdownServices.ExtractTextBlocks(markdown);

        Assert.Empty(result);
    }

    [Fact]
    public void ExtractTextBlocks_WhenImageHasNoAltText_UsesUrlAsDescription()
    {
        var markdown = "![](https://example.com/empty-alt.png)";

        var result = _markdownServices.ExtractTextBlocks(markdown).ToArray();

        Assert.Single(result);
        AssertBlock(result[0], "https://example.com/empty-alt.png", "https://example.com/empty-alt.png", true);
    }

    [Fact]
    public void ExtractTextBlocks_WhenLinkContainsNestedFormatting_ExtractsReadableDescription()
    {
        var markdown = "[texto con **énfasis**](https://example.com/formatted)";

        var result = _markdownServices.ExtractTextBlocks(markdown).ToArray();

        Assert.Single(result);
        AssertBlock(result[0], "https://example.com/formatted", "texto con énfasis", false);
    }

    private static void AssertBlock(
        MarkdownTextBlock actual,
        string expectedUrl,
        string expectedDescription,
        bool expectedIsImage)
    {
        Assert.Equal(expectedUrl, actual.Url);
        Assert.Equal(expectedDescription, actual.Description);
        Assert.Equal(expectedIsImage, actual.IsImage);
    }
}


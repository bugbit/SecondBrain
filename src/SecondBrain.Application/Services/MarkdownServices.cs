using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using System.Text;

using SecondBrain.Application.Interfaces;
using SecondBrain.Application.Models;

namespace SecondBrain.Application.Services;

public sealed class MarkdownServices : IMarkdownServices
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .UseAutoLinks()
        .Build();

    public IReadOnlyList<MarkdownTextBlock> ExtractTextBlocks(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return [];
        }

        var document = Markdown.Parse(markdown, Pipeline);
        return document
            .Descendants<Inline>()
            .Select(inline => CreateTextBlock(inline))
            .Where(textBlock => textBlock is not null)
            .Select(textBlock => textBlock!)
            .ToList();
    }

    private static MarkdownTextBlock? CreateTextBlock(Inline inline)
    {
        return inline switch
        {
            LinkInline linkInline => CreateLinkBlock(linkInline),
            AutolinkInline autolinkInline => CreateAutolinkBlock(autolinkInline),
            _ => null
        };
    }

    private static MarkdownTextBlock? CreateLinkBlock(LinkInline linkInline)
    {
        var url = linkInline.Url?.Trim();

        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        return new MarkdownTextBlock(
            url,
            GetDescription(linkInline, url),
            linkInline.IsImage);
    }

    private static MarkdownTextBlock? CreateAutolinkBlock(AutolinkInline autolinkInline)
    {
        var url = autolinkInline.Url.Trim();

        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        return new MarkdownTextBlock(
            url,
            url,
            false);
    }

    private static string GetDescription(LinkInline linkInline, string fallbackUrl)
    {
        var description = ExtractInlineText(linkInline.FirstChild).Trim();

        if (!string.IsNullOrWhiteSpace(description))
        {
            return description;
        }

        if (!string.IsNullOrWhiteSpace(linkInline.Title))
        {
            return linkInline.Title.Trim();
        }

        return fallbackUrl;
    }

    private static string ExtractInlineText(Inline? inline)
    {
        if (inline is null)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();

        for (var current = inline; current is not null; current = current.NextSibling)
        {
            switch (current)
            {
                case LiteralInline literalInline:
                    builder.Append(literalInline.Content.ToString() ?? string.Empty);
                    break;
                case CodeInline codeInline:
                    builder.Append(codeInline.Content);
                    break;
                case LineBreakInline:
                    builder.Append(' ');
                    break;
                case ContainerInline nestedContainer:
                    builder.Append(ExtractInlineText(nestedContainer.FirstChild));
                    break;
            }
        }

        return builder.ToString();
    }
}

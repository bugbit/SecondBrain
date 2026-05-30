using SecondBrain.Application.Models;

namespace SecondBrain.Application.Interfaces;

public interface IMarkdownServices
{
    IReadOnlyList<MarkdownTextBlock> ExtractTextBlocks(string? markdown);
}


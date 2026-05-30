namespace SecondBrain.Application.Models;

public sealed class MarkdownTextBlock
{
    public MarkdownTextBlock(string url, string description, bool isImage)
    {
        Url = url;
        Description = description;
        IsImage = isImage;
    }

    public string Url { get; }

    public string Description { get; }

    public bool IsImage { get; }
}


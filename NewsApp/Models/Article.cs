using Newtonsoft.Json;

namespace NewsApp.Models;

public class Source
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}

public class Article
{
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("content")]
    public string? Content { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("image")]
    public string? Image { get; set; }

    [JsonProperty("publishedAt")]
    public DateTime? PublishedAt { get; set; }

    [JsonProperty("source")]
    public Source? Source { get; set; }

    public string DisplayContent => string.IsNullOrWhiteSpace(Content)
        ? Description ?? "No full content was provided for this article."
        : Content;
}

public class NewsResponse
{
    [JsonProperty("totalArticles")]
    public int TotalArticles { get; set; }

    [JsonProperty("articles")]
    public List<Article> Articles { get; set; } = new();
}

using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsDetailPage : ContentPage
{
    private readonly Article _article;

    public NewsDetailPage(Article article)
    {
        InitializeComponent();
        _article = article;
        LoadArticle();
    }

    private void LoadArticle()
    {
        ArticleImage.Source = _article.Image;
        TitleLabel.Text = _article.Title;
        SourceLabel.Text = _article.Source?.Name is null
            ? "Source: NewsApp"
            : $"Source: {_article.Source.Name}";
        ContentLabel.Text = _article.DisplayContent;
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

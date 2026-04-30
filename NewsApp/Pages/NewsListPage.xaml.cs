using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private readonly string _categoryName;
    private readonly ApiService _apiService = new();

    public NewsListPage(string categoryName)
    {
        InitializeComponent();
        _categoryName = categoryName;
        Title = categoryName;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadArticlesAsync();
    }

    private async Task LoadArticlesAsync()
    {
        StatusLabel.Text = $"Loading {_categoryName} articles...";
        var articles = await _apiService.GetNewsByCategoryAsync(_categoryName);
        CvArticles.ItemsSource = articles;
        StatusLabel.Text = articles.Count == 0 ? "No articles found." : $"{_categoryName} Articles";
    }

    private async void CvArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Article selectedArticle)
            return;

        CvArticles.SelectedItem = null;
        await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
    }
}

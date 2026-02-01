using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsReaderApp.Models;
using NewsReaderApp.Services;
using NewsReaderApp.Views;

namespace NewsReaderApp.ViewModels;

public partial class NewsListViewModel : BaseViewModel
{
    private readonly GuardianApiService _guardianApiService;

    public ObservableCollection<Article> Articles { get; } = new();

    [ObservableProperty]
    private string _searchQuery;

    [ObservableProperty]
    private string _selectedCategory;

    public ObservableCollection<string> Categories { get; } = new()
    {
        "All", "Sport", "Technology", "Business", "World", "Science", "Culture"
    };

    public NewsListViewModel(GuardianApiService guardianApiService)
    {
        _guardianApiService = guardianApiService;
        SelectedCategory = "All";
        Title = "Guardian News";
    }

    [RelayCommand]
    private async Task LoadNewsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var articles = await _guardianApiService.GetNewsAsync(SearchQuery, SelectedCategory);
            
            Articles.Clear();
            foreach (var article in articles)
            {
                Articles.Add(article);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoToDetailsAsync(Article article)
    {
        if (article is null) return;

        await Shell.Current.GoToAsync(nameof(NewsDetailPage), new Dictionary<string, object>
        {
            { "Article", article }
        });
    }

    [RelayCommand]
    private async Task PerformSearchAsync()
    {
        await LoadNewsAsync();
    }
    
 

    partial void OnSelectedCategoryChanged(string value)
    {
        _ = LoadNewsAsync();
    }
}

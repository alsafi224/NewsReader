using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsReaderApp.Models;

namespace NewsReaderApp.ViewModels;

[QueryProperty(nameof(Article), "Article")]
public partial class NewsDetailViewModel : BaseViewModel
{
    [ObservableProperty]
    private Article _article;

    [ObservableProperty]
    private bool _showFullArticle;

    [RelayCommand]
    private void ToggleFullArticle()
    {
        ShowFullArticle = !ShowFullArticle;
    }
}

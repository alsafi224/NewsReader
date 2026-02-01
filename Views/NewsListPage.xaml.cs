using NewsReaderApp.ViewModels;

namespace NewsReaderApp.Views;

public partial class NewsListPage : ContentPage
{
    private readonly NewsListViewModel _viewModel;

    public NewsListPage(NewsListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_viewModel.Articles.Any())
        {
            await _viewModel.LoadNewsCommand.ExecuteAsync(null);
        }
    }
}

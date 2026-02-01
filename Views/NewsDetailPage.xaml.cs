using NewsReaderApp.ViewModels;

namespace NewsReaderApp.Views;

public partial class NewsDetailPage : ContentPage
{
    public NewsDetailPage(NewsDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

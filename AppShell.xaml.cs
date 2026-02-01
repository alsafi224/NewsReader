using NewsReaderApp.Views;

namespace NewsReaderApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(NewsDetailPage), typeof(NewsDetailPage));
    }
}

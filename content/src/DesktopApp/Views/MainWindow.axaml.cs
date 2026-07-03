using Avalonia.Controls;

namespace Company.DesktopApp.Views;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(Company.DesktopApp.ViewModels.MainWindowViewModel viewModel)
        : this()
    {
        DataContext = viewModel;
    }
}

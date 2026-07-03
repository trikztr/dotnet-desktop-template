using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace Company.DesktopApp.ViewModels;

public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly Company.DesktopApp.Services.IWelcomeMessageService welcomeMessageService;
    private readonly ILogger<MainWindowViewModel> logger;

    [ObservableProperty]
    private string title = "Desktop App";

    [ObservableProperty]
    private string statusMessage = "Ready.";

    [ObservableProperty]
    private DateTimeOffset lastUpdatedAt = DateTimeOffset.Now;

    public MainWindowViewModel(
        Company.DesktopApp.Services.IWelcomeMessageService welcomeMessageService,
        ILogger<MainWindowViewModel> logger
    )
    {
        this.welcomeMessageService = welcomeMessageService;
        this.logger = logger;
        RefreshStatus();
    }

    [RelayCommand]
    private void RefreshStatus()
    {
        Company.DesktopApp.Models.AppStatus status = welcomeMessageService.CreateStatus();

        StatusMessage = status.Message;
        LastUpdatedAt = status.UpdatedAt;

        logger.LogInformation("Status refreshed at {UpdatedAt}.", status.UpdatedAt);
    }
}

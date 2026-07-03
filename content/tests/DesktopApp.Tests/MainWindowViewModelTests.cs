using Company.DesktopApp.Models;
using Company.DesktopApp.Services;
using Company.DesktopApp.ViewModels;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Company.DesktopApp.Tests;

public sealed class MainWindowViewModelTests
{
    [Fact]
    public void RefreshStatusCommand_UpdatesStatusMessage()
    {
        var service = new TestWelcomeMessageService();
        var viewModel = new MainWindowViewModel(service, NullLogger<MainWindowViewModel>.Instance);

        service.NextStatus = new AppStatus(
            "Updated.",
            DateTimeOffset.Parse("2026-07-03T10:00:00Z")
        );

        viewModel.RefreshStatusCommand.Execute(null);

        Assert.Equal("Updated.", viewModel.StatusMessage);
        Assert.Equal(DateTimeOffset.Parse("2026-07-03T10:00:00Z"), viewModel.LastUpdatedAt);
    }

    private sealed class TestWelcomeMessageService : IWelcomeMessageService
    {
        public AppStatus NextStatus { get; set; } = new("Initial.", DateTimeOffset.UnixEpoch);

        public AppStatus CreateStatus()
        {
            return NextStatus;
        }
    }
}

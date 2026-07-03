using Company.DesktopApp.Infrastructure.Configuration;
using Company.DesktopApp.Models;
using Microsoft.Extensions.Options;

namespace Company.DesktopApp.Services;

public sealed class WelcomeMessageService : IWelcomeMessageService
{
    private readonly IOptions<ApplicationOptions> options;

    public WelcomeMessageService(IOptions<ApplicationOptions> options)
    {
        this.options = options;
    }

    public AppStatus CreateStatus()
    {
        return new AppStatus($"Welcome to {options.Value.Name}.", DateTimeOffset.Now);
    }
}

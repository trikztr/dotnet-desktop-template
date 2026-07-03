namespace Company.DesktopApp.Infrastructure.Configuration;

public sealed class ApplicationOptions
{
    public const string SectionName = "Application";

    public string Name { get; set; } = "Desktop App";

    public string DataFolderName { get; set; } = "Company.DesktopApp";
}

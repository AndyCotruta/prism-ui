namespace Prism.Docs.Data;

public record ChangelogEntry(string Version, DateTime Date, string[] Changes);

public static class ChangelogData
{
    public static readonly List<ChangelogEntry> Entries = new()
    {
        new("0.0.1-alpha.1", new DateTime(2026, 3, 15), new[]
        {
            "Initial public alpha release",
            "PrismButton component with 5 variants, 5 sizes, 2 shapes",
            "PrismThemeProvider with Material You seed color generation",
            "Toggle button support with accessibility",
            "Tailwind CSS v4 integration with Material You tokens",
            "Dark/light theme support with system preference detection",
            "Documentation site with interactive component playground",
        }),
    };
}

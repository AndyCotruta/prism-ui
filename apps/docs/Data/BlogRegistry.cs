namespace Prism.Docs.Data;

public record BlogEntry(string Slug, string Title, string Excerpt, DateTime Date, string[] Tags, string Author);

public static class BlogRegistry
{
    public static readonly Dictionary<string, BlogEntry> Posts = new()
    {
        ["introducing-prism-ui"] = new(
            "introducing-prism-ui",
            "Introducing Prism UI",
            "A modern Material You design system for Blazor, React, and Vue. Today we're excited to announce the public alpha of Prism UI.",
            new DateTime(2026, 3, 15),
            new[] { "announcement", "release" },
            "Andy-Aristide Cotruta"),
        ["why-material-you"] = new(
            "why-material-you",
            "Why We Chose Material You",
            "Material You is more than a design system — it's a philosophy of personalization. Here's why we built Prism UI on top of it.",
            new DateTime(2026, 3, 10),
            new[] { "design", "material-you" },
            "Andy-Aristide Cotruta"),
        ["building-cross-framework"] = new(
            "building-cross-framework",
            "Building a Cross-Framework Design System",
            "How we're building one design system that works across Blazor, React, and Vue without compromising on quality.",
            new DateTime(2026, 3, 5),
            new[] { "engineering", "architecture" },
            "Andy-Aristide Cotruta"),
    };

    public static IEnumerable<BlogEntry> GetAllOrdered() =>
        Posts.Values.OrderByDescending(p => p.Date);
}

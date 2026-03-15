namespace Prism.Docs.Components.Pages.Docs;

public partial class Theming
{
    private static readonly string _themeProviderCode = string.Join("\n",
        "@* MainLayout.razor *@",
        "@inherits LayoutComponentBase",
        "",
        "<PrismThemeProvider PrimaryColor=\"#6750a4\">",
        "    <div class=\"min-h-screen bg-surface text-on-surface\">",
        "        <TopNav />",
        "        <main>",
        "            @Body",
        "        </main>",
        "    </div>",
        "</PrismThemeProvider>"
    );

    private static readonly string _darkModeCode = string.Join("\n",
        "// Toggle dark mode by setting data-theme on the root element",
        "function toggleTheme() {",
        "    const root = document.documentElement;",
        "    const current = root.dataset.theme;",
        "    root.dataset.theme = current === 'dark' ? 'light' : 'dark';",
        "    localStorage.setItem('theme', root.dataset.theme);",
        "}",
        "",
        "// On page load, restore the saved preference",
        "const saved = localStorage.getItem('theme') ?? 'light';",
        "document.documentElement.dataset.theme = saved;"
    );

    private static readonly string _customizationCode = string.Join("\n",
        "/* app.css — override specific Material You tokens */",
        ":root {",
        "    /* Increase primary chroma for a more vibrant brand color */",
        "    --md-sys-color-primary: #5b3d9e;",
        "",
        "    /* Use a custom surface color */",
        "    --md-sys-color-surface: #faf9ff;",
        "}",
        "",
        "[data-theme=\"dark\"] {",
        "    /* Fine-tune the dark mode primary */",
        "    --md-sys-color-primary: #cfbcff;",
        "}"
    );

    private record TokenInfo(string Tailwind, string CssVar, string Role);

    private readonly TokenInfo[] _tokens =
    [
        new("bg-primary / text-primary", "--md-sys-color-primary", "Key brand color for interactive elements"),
        new("bg-on-primary / text-on-primary", "--md-sys-color-on-primary", "Text/icons on primary backgrounds"),
        new("bg-primary-container", "--md-sys-color-primary-container", "Tonal container for primary"),
        new("bg-secondary / text-secondary", "--md-sys-color-secondary", "Secondary accent color"),
        new("bg-secondary-container", "--md-sys-color-secondary-container", "Tonal container for secondary"),
        new("bg-tertiary / text-tertiary", "--md-sys-color-tertiary", "Tertiary accent color"),
        new("bg-surface", "--md-sys-color-surface", "Main page background"),
        new("bg-surface-variant", "--md-sys-color-surface-variant", "Slight elevation above surface"),
        new("bg-surface-container", "--md-sys-color-surface-container", "Card and container background"),
        new("text-on-surface", "--md-sys-color-on-surface", "Primary text on surface"),
        new("text-on-surface-variant", "--md-sys-color-on-surface-variant", "Secondary / muted text"),
        new("border-outline", "--md-sys-color-outline", "Borders and dividers"),
        new("border-outline/20", "--md-sys-color-outline (opacity)", "Subtle borders with transparency"),
        new("bg-error / text-error", "--md-sys-color-error", "Error states"),
        new("bg-scrim", "--md-sys-color-scrim", "Modal and overlay backgrounds"),
    ];
}

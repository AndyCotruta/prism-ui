namespace Prism.Docs.Components.Pages.Docs;

public partial class Installation
{
    private static readonly string _installCode =
        "dotnet add package Prism.Blazor";

    private static readonly string _importsCode = string.Join("\n",
        "@* Add to your _Imports.razor *@",
        "@using Prism.Blazor.Components",
        "@using Prism.Blazor.Components.Theme",
        "@using Prism.Blazor.Components.Actions",
        "@using Prism.Blazor.Enums.Actions"
    );

    private static readonly string _themeProviderCode = string.Join("\n",
        "@* MainLayout.razor *@",
        "@inherits LayoutComponentBase",
        "",
        "<PrismThemeProvider PrimaryColor=\"#6750a4\">",
        "    <div class=\"min-h-screen bg-surface text-on-surface\">",
        "        @Body",
        "    </div>",
        "</PrismThemeProvider>"
    );

    private static readonly string _firstComponentCode = string.Join("\n",
        "@page \"/counter\"",
        "",
        "<h1 class=\"text-2xl font-bold text-on-surface mb-6\">Counter</h1>",
        "",
        "<div class=\"flex flex-wrap gap-3\">",
        "    @* Filled button (default) *@",
        "    <PrismButton Text=\"Increment\"",
        "                 Variant=\"ButtonVariant.Filled\"",
        "                 LeadingIcon=\"add\"",
        "                 OnClick=\"@(() => count++)\" />",
        "",
        "    @* Outlined button *@",
        "    <PrismButton Text=\"Reset\"",
        "                 Variant=\"ButtonVariant.Outlined\"",
        "                 OnClick=\"@(() => count = 0)\" />",
        "",
        "    @* Text button *@",
        "    <PrismButton Text=\"Cancel\"",
        "                 Variant=\"ButtonVariant.Text\" />",
        "</div>",
        "",
        "<p class=\"mt-4 text-on-surface-variant\">Current count: @count</p>",
        "",
        "@code {",
        "    private int count = 0;",
        "}"
    );
}

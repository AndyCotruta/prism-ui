namespace Prism.Docs.Components.Pages.Docs;

public partial class DocsIndex
{
    private static readonly string _quickStartCode = string.Join("\n",
        "@* 1. Install the NuGet package *@",
        "@* dotnet add package Prism.Blazor *@",
        "",
        "@* 2. Add to _Imports.razor *@",
        "@using Prism.Blazor.Components.Actions",
        "@using Prism.Blazor.Enums.Actions",
        "",
        "@* 3. Wrap your app in a theme provider *@",
        "<PrismThemeProvider PrimaryColor=\"#6750a4\">",
        "    @Body",
        "</PrismThemeProvider>",
        "",
        "@* 4. Start using components *@",
        "<PrismButton Text=\"Get Started\"",
        "             Variant=\"ButtonVariant.Filled\"",
        "             LeadingIcon=\"rocket_launch\" />"
    );
}

using Microsoft.AspNetCore.Components;

namespace Prism.Docs.Components.Shared;

public partial class DocsThemeInit
{
    [Parameter]
    public string PrimaryColor { get; set; } = "#6750a4";

    [Parameter]
    public bool DarkMode { get; set; } = false;
}

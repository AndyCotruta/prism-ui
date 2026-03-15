# Blazor Component Library

The active implementation of Prism UI. All components live here.

## Component Creation Checklist

When creating a new component (e.g., `PrismCard`):

### 1. Enums (if component has variants)
Create `Enums/{Category}/{Name}Enums.cs`:
```csharp
namespace Prism.Blazor.Enums.{Category};

public enum CardVariant { Elevated, Filled, Outlined }
```

### 2. Razor Markup
Create `Components/{Category}/Prism{Name}.razor`:
```razor
@using Prism.Blazor.Components.Base
@using Prism.Blazor.Enums.{Category}
@inherits PrismComponentBase

<div class="@GetClasses()" @attributes="BuildAttributes()">
    @ChildContent
</div>

@code {
    private string GetClasses() => BuildCssClass("base-classes", GetVariantClasses());
    private string GetVariantClasses() => Variant switch {
        // Tailwind classes per variant
    };
}
```

### 3. Code-Behind
Create `Components/{Category}/Prism{Name}.razor.cs`:
```csharp
using Microsoft.AspNetCore.Components;
namespace Prism.Blazor.Components.{Category};

public partial class Prism{Name}
{
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public CardVariant Variant { get; set; } = CardVariant.Filled;
}
```

## Key Patterns from PrismButton (reference implementation)

### Variant → Tailwind mapping
```csharp
private string GetVariantClasses() => Variant switch
{
    ButtonVariant.Filled => "bg-primary text-on-primary hover:bg-primary/90",
    ButtonVariant.Outlined => "border-2 border-outline bg-transparent text-primary",
    // ...
};
```

### Size → explicit pixel values
```csharp
ButtonSize.Small => "px-[16px] font-[500] text-[14px] leading-[20px] h-[40px]",
```

### Icon support
- Icons use Material Symbols Outlined (loaded from Google Fonts CDN per-icon)
- Icon size classes: `icon-20`, `icon-24`, `icon-32`, `icon-40`, `icon-48`
- Icons go in a `<span class="material-symbols-outlined">icon_name</span>`

### JS Interop pattern (for interactive features)
```csharp
[Inject] public required IJSRuntime JSRuntime { get; set; }
private IJSObjectReference? jsModule;

protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (firstRender)
    {
        jsModule = await JSRuntime.InvokeAsync<IJSObjectReference>(
            "import", "./_content/Prism.Blazor/js/components/{module}.js");
    }
}
```

## File Locations

| What | Where |
|------|-------|
| Base class | `src/Prism.Blazor/Components/Base/PrismComponentBase.cs` |
| Button (reference) | `src/Prism.Blazor/Components/Actions/PrismButton.razor{.cs}` |
| Theme provider | `src/Prism.Blazor/Components/Theme/PrismThemeProvider.razor{.cs}` |
| Theme JS | `src/Prism.Blazor/wwwroot/js/theme-generator.js` |
| Ripple JS | `src/Prism.Blazor/wwwroot/js/components/ripple.js` |
| Tailwind input | `src/Prism.Blazor/wwwroot/css/tailwind/input.css` |
| Tailwind output | `src/Prism.Blazor/wwwroot/css/tailwind/output.css` (compiled, don't edit) |
| Enums | `src/Prism.Blazor/Enums/{Category}/{Name}Enums.cs` |
| Tests | `tests/Prism.Blazor.Tests/` |

## Testing

- Framework: xUnit with Microsoft.NET.Test.Sdk
- Run: `dotnet test` from repo root
- Test project references `Prism.Blazor` directly
- Consider bUnit for Blazor component testing (not yet added)

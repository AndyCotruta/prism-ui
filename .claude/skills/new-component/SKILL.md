---
name: new-component
description: Scaffold a new Prism UI Blazor component with enum, razor, and code-behind files
---

# New Component Scaffolding

Create a new Prism UI component with all required files following the established patterns.

## Arguments

The user provides: `<ComponentName>` and `<Category>` (e.g., `/new-component Card Layout`)

If the user doesn't specify a category, ask which one:
- **Actions** — Buttons, FABs, icon buttons
- **Data** — Tables, lists, badges, chips, avatars
- **Feedback** — Snackbars, dialogs, progress, tooltips
- **Forms** — Text fields, selects, checkboxes, radios, switches, sliders
- **Layout** — Cards, dividers, grids, containers
- **Navigation** — Tabs, nav bars, drawers, breadcrumbs

## Steps

### 1. Create Enums

Create `packages/blazor/src/Prism.Blazor/Enums/{Category}/{Name}Enums.cs`:

```csharp
namespace Prism.Blazor.Enums.{Category};

/// <summary>
/// {Name} visual style variants following Material You design.
/// </summary>
public enum {Name}Variant
{
    // Add Material You variants appropriate for this component
}
```

Ask the user what variants/sizes/shapes make sense for this component. This is a meaningful design decision — reference Material Design 3 specs.

### 2. Create Razor Markup

Create `packages/blazor/src/Prism.Blazor/Components/{Category}/Prism{Name}.razor`:

```razor
@using Prism.Blazor.Components.Base
@using Prism.Blazor.Enums.{Category}

@inherits PrismComponentBase

<div class="@GetClasses()" @attributes="BuildAttributes()">
    @ChildContent
</div>

@code {
    private string GetClasses()
    {
        var baseClasses = ""; // Tailwind base classes
        return BuildCssClass(baseClasses, GetVariantClasses());
    }

    private string GetVariantClasses()
    {
        return Variant switch
        {
            // Map each variant to Tailwind classes using Material You tokens
            // Use: bg-primary, text-on-primary, bg-surface, border-outline, etc.
            _ => ""
        };
    }
}
```

### 3. Create Code-Behind

Create `packages/blazor/src/Prism.Blazor/Components/{Category}/Prism{Name}.razor.cs`:

```csharp
using Microsoft.AspNetCore.Components;
using Prism.Blazor.Enums.{Category};

namespace Prism.Blazor.Components.{Category};

/// <summary>
/// Material You {Name} component.
/// </summary>
public partial class Prism{Name}
{
    /// <summary>
    /// Child content rendered inside the component.
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Visual style variant.
    /// </summary>
    [Parameter] public {Name}Variant Variant { get; set; } = {Name}Variant.{Default};
}
```

### 4. Add Demo Section

Add a showcase section to `apps/blazor-demo-server/Components/Pages/Home.razor` demonstrating all variants.

### 5. Rebuild Tailwind (if new utility classes used)

```bash
npx @tailwindcss/cli -i packages/blazor/src/Prism.Blazor/wwwroot/css/tailwind/input.css -o packages/blazor/src/Prism.Blazor/wwwroot/css/tailwind/output.css
```

### 6. Verify Build

```bash
dotnet build
```

## Reference

Use `PrismButton` as the reference implementation:
- Markup: `packages/blazor/src/Prism.Blazor/Components/Actions/PrismButton.razor`
- Code-behind: `packages/blazor/src/Prism.Blazor/Components/Actions/PrismButton.razor.cs`
- Enums: `packages/blazor/src/Prism.Blazor/Enums/Actions/ButtonEnums.cs`

## Design Principles

- All colors from Material You tokens (`bg-primary`, `text-on-surface`, `border-outline`)
- Never hardcode colors — everything through the theme system
- Sizes use explicit pixel values in brackets: `px-[16px]`, `h-[40px]`
- All public parameters need `[Parameter]` attribute + XML doc comment
- Use `BuildCssClass()` from base class, switch expressions for variant mapping
